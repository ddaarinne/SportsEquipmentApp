using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SportsEquipmentApp
{
    public class BidirectionalList
    {
        private int _count;
        private ListNode? _iteratorNode;

        // References to the first and last elements of the list (nullable)
        public ListNode? Head { get; private set; }
        public ListNode? Tail { get; private set; }

        // Property (reading) - length of the list (number of nodes)
        public int Count => _count;

        public BidirectionalList()
        {
            Head = null;
            Tail = null;
            _count = 0;
            _iteratorNode = null;
        }

        // Helper to clear the list
        public void Clear()
        {
            Head = null;
            Tail = null;
            _count = 0;
            _iteratorNode = null;
        }

        // Helper to add at the beginning
        public void AddFirst(SportsEquipment item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot add a null item to the list.");

            var newNode = new ListNode(item);
            if (Head == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                newNode.Next = Head;
                Head.Prev = newNode;
                Head = newNode;
            }
            _count++;
        }

        // Helper to add at the end
        public void AddLast(SportsEquipment item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot add a null item to the list.");

            var newNode = new ListNode(item);
            if (Tail == null)
            {
                Head = Tail = newNode;
            }
            else
            {
                newNode.Prev = Tail;
                Tail.Next = newNode;
                Tail = newNode;
            }
            _count++;
        }

        // a) Method of adding an element to the middle of the list
        public void AddInMiddle(SportsEquipment item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot add a null item to the list.");

            // Calculate middle index
            int middleIndex = _count / 2;

            if (_count == 0 || middleIndex == 0)
            {
                AddFirst(item);
            }
            else if (middleIndex >= _count)
            {
                AddLast(item);
            }
            else
            {
                var newNode = new ListNode(item);
                var current = GetNodeAt(middleIndex);

                newNode.Next = current;
                newNode.Prev = current.Prev;

                if (current.Prev != null)
                {
                    current.Prev.Next = newNode;
                }
                current.Prev = newNode;

                _count++;
            }
        }

        // b) Method of removing an element from the n-position of the list
        public void RemoveAt(int position)
        {
            if (position < 0 || position >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(position), $"Position {position} is out of list bounds (0 to {_count - 1}).");
            }

            ListNode nodeToRemove = GetNodeAt(position);

            // If it is the only element
            if (nodeToRemove == Head && nodeToRemove == Tail)
            {
                Head = null;
                Tail = null;
            }
            // If it is the Head
            else if (nodeToRemove == Head)
            {
                Head = Head.Next;
                if (Head != null)
                {
                    Head.Prev = null;
                }
            }
            // If it is the Tail
            else if (nodeToRemove == Tail)
            {
                Tail = Tail.Prev;
                if (Tail != null)
                {
                    Tail.Next = null;
                }
            }
            // In the middle
            else
            {
                // We checked that nodeToRemove is not head or tail, so nodeToRemove.Prev and nodeToRemove.Next are not null
                nodeToRemove.Prev!.Next = nodeToRemove.Next;
                nodeToRemove.Next!.Prev = nodeToRemove.Prev;
            }

            _count--;
        }

        // c) Reading indexer and changing the value specified by the node's number (0-based)
        public SportsEquipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is out of list bounds (0 to {_count - 1}).");
                }
                return GetNodeAt(index).Value;
            }
            set
            {
                if (index < 0 || index >= _count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index), $"Index {index} is out of list bounds (0 to {_count - 1}).");
                }
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Cannot set a list element to null.");
                }
                GetNodeAt(index).Value = value;
            }
        }

        // Helper to retrieve the ListNode at a specific index
        private ListNode GetNodeAt(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }

            ListNode? current;
            // Optimize lookup by starting from Head or Tail based on proximity
            if (index < _count / 2)
            {
                current = Head;
                for (int i = 0; i < index; i++)
                {
                    current = current?.Next;
                }
            }
            else
            {
                current = Tail;
                for (int i = _count - 1; i > index; i--)
                {
                    current = current?.Prev;
                }
            }

            if (current == null)
            {
                throw new InvalidOperationException("List structure is corrupted.");
            }

            return current;
        }

        // e) List iteration methods, starting from the last (from tail to head)
        
        // Method of getting the initial value (returns the value at Tail)
        public SportsEquipment GetIteratorStart()
        {
            if (Tail == null)
            {
                throw new InvalidOperationException("Cannot iterate an empty list.");
            }
            _iteratorNode = Tail;
            return _iteratorNode.Value;
        }

        // Method of getting the next value
        public bool GetIteratorNext(out SportsEquipment? nextValue)
        {
            if (_iteratorNode == null || _iteratorNode.Prev == null)
            {
                nextValue = null;
                _iteratorNode = null;
                return false;
            }
            _iteratorNode = _iteratorNode.Prev;
            nextValue = _iteratorNode.Value;
            return true;
        }

        // f) Method of sorting the list by weight in ascending order (bubble sort method)
        public void BubbleSort()
        {
            if (Head == null || Head.Next == null)
                return; // 0 or 1 element is already sorted

            bool swapped;
            do
            {
                swapped = false;
                ListNode current = Head;
                while (current.Next != null)
                {
                    if (current.Value.Weight > current.Next.Value.Weight)
                    {
                        // Swap values
                        SportsEquipment temp = current.Value;
                        current.Value = current.Next.Value;
                        current.Next.Value = temp;
                        swapped = true;
                    }
                    current = current.Next;
                }
            } while (swapped);
        }

        // g) Search for list items according to the task criteria / custom predicate
        public BidirectionalList Search(Func<SportsEquipment, bool> predicate)
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate), "Search predicate cannot be null.");

            var results = new BidirectionalList();
            ListNode? current = Head;
            while (current != null)
            {
                if (predicate(current.Value))
                {
                    results.AddLast(current.Value);
                }
                current = current.Next;
            }
            return results;
        }

        // Serialization of ATD values to JSON
        public void Serialize(string filePath)
        {
            var itemsList = new List<SportsEquipment>();
            ListNode? current = Head;
            while (current != null)
            {
                itemsList.Add(current.Value);
                current = current.Next;
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(itemsList, options);
            
            // Ensure directory exists
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, jsonString);
        }

        // Deserialization of ATD values from JSON
        public void Deserialize(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The serialization file was not found: {filePath}");
            }

            string jsonString = File.ReadAllText(filePath);
            var itemsList = JsonSerializer.Deserialize<List<SportsEquipment>>(jsonString);

            Clear();
            if (itemsList != null)
            {
                foreach (var item in itemsList)
                {
                    AddLast(item);
                }
            }
        }
    }
}
