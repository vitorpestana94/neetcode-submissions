public class KthLargest {
public int K {  get; set; }
public PriorityQueue<int, int> Queue = new(Comparer<int>.Create((x,y) => y.CompareTo(x)));

public KthLargest(int k, int[] nums)
{
    K = k;
    
    foreach(int num in nums)
    {
        Queue.Enqueue(num, num);
    }
}

public int Add(int val)
{
    Queue.Enqueue(val, val);

    int num = 0;
    int[] aux = new int[K];

    for (int i = 0; i < K; i++)
    {
        num = Queue.Dequeue();
        aux[i] = num;
    }

    foreach(int n in aux)
    {
        Queue.Enqueue(n, n);
    }

    return num;
}
}
