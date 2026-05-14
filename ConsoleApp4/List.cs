using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab7
{
    /// вузол
    public class Node
    {
        public float Data { get; set; }
        public Node Next { get; set; }

        public Node(float data)
        {
            Data = data;
            Next = null;
        }
    }

    /// односпрямований зв'язаний список 
    public class List : IEnumerable<float>
    {
        private Node head;
        public int Count { get; private set; }

     /// Індексатор
        public float this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                {
                    return 0f;
                }
                    Node current = head;
                for (int i = 0; i < index; i++)
                {
                    current = current.Next;
                }
                    return current.Data;
            }
        }

        public List()
        {
            head = null;
            Count = 0;
        }

        /// додавання елемента
        public void Add(float data)
        {
            Node newNode = new Node(data);
            if (head == null)
            {
                head = newNode;
            }
            else if (head.Next == null)
            {
                head.Next = newNode;
            }
            else
            {
                Node second = head.Next;
                newNode.Next = second.Next;
                second.Next = newNode;
            }
            Count++;
        }

       /// видалення елемента
        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
            {
                return;
            }

            if (index == 0)
            {
                head = head.Next;
            }
            else
            {
                Node prev = head;
                for (int i = 0; i < index - 1; i++) prev = prev.Next;
                prev.Next = prev.Next?.Next;
            }
            Count--;
        }

      /// знайти перше значення більше за задане в 2 рази
        public bool FindFirstGreaterThanTwice(float val, out float res)
        {
            float limit = val * 2;
            foreach (float item in this)
            {
                if (item > limit) { res = item; return true; }
            }
            res = 0; 
            return false;
        }

       /// знайти кількість елементів, більших за задане значення
        public int CountGreaterThan(float limit)
        {
            int c = 0;
            foreach (float item in this)
            {
                if (item > limit)
                {
                    c++;
                }
                }
                return c;
        }

        /// отримати новий список зі значень більших за задане 
        public List GetNewListGreater(float limit)
        {
            List nl = new List();
            foreach (float item in this)
            {
                if (item > limit)
                {
                    nl.Add(item);
                }
                }
                return nl;
        }

       /// видалити елементи, які більші за середнє значення
        public void RemoveAboveAverage()
        {
            if (Count == 0)
            {
                return;
                }
                float sum = 0;
            foreach (float f in this)
            {
                sum += f;
            }

            float avg = sum / Count;

            while (head != null && head.Data > avg) { 
                head = head.Next; Count--; 
            }
            Node curr = head;
            while (curr != null && curr.Next != null)
            {
                if (curr.Next.Data > avg)
                {
                    curr.Next = curr.Next.Next; Count--;
                }
                else
                {
                    curr = curr.Next;
                }
                }
            }
        public IEnumerator<float> GetEnumerator()
        {
            Node curr = head;
            while (curr != null) { 
                yield return curr.Data; curr = curr.Next; 
            }
        }
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}