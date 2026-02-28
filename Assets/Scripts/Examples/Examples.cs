using System.Collections.Generic;
using UnityEngine;


public class Examples: MonoBehaviour
{
    private Stack<int> stackOfNumbers = new();
    private Queue<int> queueOfNumbers = new();

    private void Start()
    {
        stackOfNumbers.Push(0);
        stackOfNumbers.Push(29);
        stackOfNumbers.Push(4);
        stackOfNumbers.Pop();

    }
}