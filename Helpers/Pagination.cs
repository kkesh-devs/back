namespace KKESH_ROP.Helpers;

public class Pagination<T>
{
    public int Page { get; init; }           // page number
    public int Total { get; init; }          // total number of documents
    public IReadOnlyList<T> Items { get; init; } = []; // the data
}