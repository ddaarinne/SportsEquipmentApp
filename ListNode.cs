namespace SportsEquipmentApp
{
    public class ListNode
    {
        public SportsEquipment Value { get; set; }
        public ListNode? Next { get; set; }
        public ListNode? Prev { get; set; }

        public ListNode(SportsEquipment value)
        {
            Value = value;
            Next = null;
            Prev = null;
        }
    }
}
