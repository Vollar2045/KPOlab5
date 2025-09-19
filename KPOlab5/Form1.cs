using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace KPOlab5
{
    public partial class Form1 : Form
    {
        private Stack stack;

        public Form1()
        {
            InitializeComponent();
            stack = new Stack();
            UpdateDisplay();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNumber();
        }
        private void btnSort_Click(object sender, EventArgs e)
        {
            SortStack();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearStack();
        }
        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                AddNumber();
                e.Handled = true; 
            }
        }
        private void AddNumber()
        {
            if (int.TryParse(txtInput.Text, out int number))
            {
                stack.Push(number);
                txtInput.Clear();
                txtInput.Focus(); 
                UpdateDisplay(true,false);
            }
            else
            {
                MessageBox.Show("Введите корректное число!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SortStack()
        {
            if (stack.IsEmpty())
            {
                MessageBox.Show("Стек пуст! Добавьте элементы для сортировки.",
                    "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                UpdateDisplay(true, false);
                stack.SortDescending();
                UpdateDisplay(false,true);
                MessageBox.Show("Стек успешно отсортирован по убыванию!",
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сортировке: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void ClearStack()
        {
            if (MessageBox.Show("Вы уверены, что хотите очистить стек?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                stack = new Stack();
                lstOriginal.Items.Clear();
                lstSorted.Items.Clear();
            }
        }
        private void UpdateDisplay(bool showOriginal = true, bool showSorted = true)
        {
            if (showOriginal)
            {
                lstOriginal.Items.Clear();
                int[] originalArray = stack.ToArray();

                if (originalArray.Length == 0)
                {
                    lstOriginal.Items.Add("Стек пуст");
                }
                else
                {                    
                    for (int i = 0; i < originalArray.Length; i++)
                    {
                        lstOriginal.Items.Add($"{originalArray[i]}");
                    }
                }
            }
            if (showSorted)
            {
                lstSorted.Items.Clear();
                int[] sortedArray = stack.ToArray();
                if (sortedArray.Length == 0)
                {
                    lstSorted.Items.Add("Стек пуст");
                }
                else
                {                   
                    for (int i = 0; i < sortedArray.Length; i++)
                    {
                        lstSorted.Items.Add($"{sortedArray[i]}");
                    }
                }
            }
        }
    }
}

public class StackNode
{
    public int Data { get; set; }
    public StackNode Next { get; set; }
    public StackNode(int data)
    {
        Data = data;
        Next = null;
    }
}
public class Stack
{
    private StackNode top;
    public bool IsEmpty()
    {
        return top == null;
    }
    public void Push(int data)
    {
        StackNode newNode = new StackNode(data);
        newNode.Next = top;
        top = newNode;
    }
    public int Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст");
        int data = top.Data;
        top = top.Next;
        return data;
    }
    public int Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст");
        return top.Data;
    }    
    public void SortDescending()
    {
        if (IsEmpty() || top.Next == null)
            return;
        Stack tempStack = new Stack();
        while (!IsEmpty())
        {
            int temp = Pop();
            while (!tempStack.IsEmpty() && tempStack.Peek() < temp)
            {
                Push(tempStack.Pop());
            }
            tempStack.Push(temp);
        }
        while (!tempStack.IsEmpty())
        {
            Push(tempStack.Pop());
        }
    }
    public int[] ToArray()
    {
        if (IsEmpty())
            return new int[0];
        Stack tempStack1 = new Stack(); 
        Stack tempStack2 = new Stack(); 
        int count = 0;
        while (!IsEmpty())
        {
            int element = Pop();
            count++;
            tempStack1.Push(element); 
        }
        while (!tempStack1.IsEmpty())
        {
            int element = tempStack1.Pop();
            tempStack2.Push(element); 
        }
        int[] array = new int[count];
        for (int i = 0; i < count; i++)
        {
            int element = tempStack2.Pop();
            array[i] = element;
            Push(element); 
        }
        return array;
    }    
}

public struct Student
{
    string LastName { get; set; }
    string GroupNumber { get; set; }
    GradeStack Grades { get; set; }
}
public class RingNode
{
    public Student Data { get; set; }
    public RingNode Next { get; set; }
    public RingNode Previous { get; set; }

    public RingNode(Student student)
    {
        Data = student;
        Next = this;
        Previous = this;
    }
}

public class Ring
{
    private RingNode head;
    private int count;
    public bool IsEmpty => head == null;
    public int Count => count;
    public void Add(Student student)
    {
        RingNode newNode = new RingNode(student);

        if (IsEmpty)
        {
            head = newNode;
        }
        else
        {
            RingNode tail = head.Previous;

            tail.Next = newNode;
            newNode.Previous = tail;

            newNode.Next = head;
            head.Previous = newNode;
        }
        count++;
    }
    public bool RemoveAt(int index)
    {
        if (index < 0 || index >= count) return false;

        RingNode current = GetNodeAt(index);

        if (count == 1)
        {
            head = null;
        }
        else
        {
            current.Previous.Next = current.Next;
            current.Next.Previous = current.Previous;

            if (current == head)
                head = head.Next;
        }
        count--;
        return true;
    }

    // Поиск по фамилии
    public List<Student> FindByLastName(string lastName)
    {
        var result = new List<Student>();
        if (IsEmpty) return result;

        RingNode current = head;
        do
        {
            if (current.Data.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                result.Add(current.Data);
            current = current.Next;
        } while (current != head);

        return result;
    }

    // Сортировка по фамилии
    public void SortByLastName()
    {
        if (count <= 1) return;

        // Преобразуем в список, сортируем и перестраиваем кольцо
        var students = ToList();
        students = students.OrderBy(s => s.LastName).ToList();
        RebuildRing(students);
    }

    // Сортировка по номеру группы
    public void SortByGroupNumber()
    {
        if (count <= 1) return;

        var students = ToList();
        students = students.OrderBy(s => s.GroupNumber).ToList();
        RebuildRing(students);
    }

    // Удаление студентов с 3+ неудовлетворительными оценками
    public int RemoveWithBadGrades()
    {
        int removedCount = 0;
        RingNode current = head;

        for (int i = 0; i < count; i++)
        {
            RingNode next = current.Next;

            if (current.Data.Grades.CountUnsatisfactory() >= 3)
            {
                RemoveNode(current);
                removedCount++;
            }

            current = next;
        }

        return removedCount;
    }

    // Вспомогательные методы
    private RingNode GetNodeAt(int index)
    {
        RingNode current = head;
        for (int i = 0; i < index; i++)
            current = current.Next;
        return current;
    }

    private void RemoveNode(RingNode node)
    {
        node.Previous.Next = node.Next;
        node.Next.Previous = node.Previous;

        if (node == head)
            head = head.Next;

        count--;
    }

    private List<Student> ToList()
    {
        var list = new List<Student>();
        if (IsEmpty) return list;

        RingNode current = head;
        do
        {
            list.Add(current.Data);
            current = current.Next;
        } while (current != head);

        return list;
    }

    private void RebuildRing(List<Student> students)
    {
        head = null;
        count = 0;

        foreach (var student in students)
        {
            Add(student);
        }
    }

    public Student[] ToArray()
    {
        return ToList().ToArray();
    }
}