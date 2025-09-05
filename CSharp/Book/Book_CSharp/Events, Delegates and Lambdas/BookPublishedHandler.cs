internal class BookPublishedHandler
{
    private object notifyInventorySystem;

    public BookPublishedHandler(object notifyInventorySystem)
    {
        this.notifyInventorySystem = notifyInventorySystem;
    }
}