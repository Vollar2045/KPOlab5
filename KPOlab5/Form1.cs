using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace KPOlab5
{
    public partial class Form1 : Form
    {
        private Stack stack;
        private Ring studentsRing;
        public Form1()
        {
            InitializeComponent();
            stack = new Stack();
            UpdateDisplay();
            studentsRing = new Ring();
            SetupDataGridView();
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
                UpdateDisplay(true, false);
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
                UpdateDisplay(false, true);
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
        private void SetupDataGridView()
        {
            dataGridViewStudents.AutoGenerateColumns = false;
            dataGridViewStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "LastName",
                HeaderText = "Фамилия",
                DataPropertyName = "LastName",
                Width = 150
            });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "GroupNumber",
                HeaderText = "Номер группы",
                DataPropertyName = "GroupNumber",
                Width = 120
            });
            dataGridViewStudents.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Grades",
                HeaderText = "Оценки",
                DataPropertyName = "GradesString",
                Width = 200
            });
        }
        private void ClearInputFields()
        {
            txtLastName.Clear();
            txtGroupNumber.Clear();
            txtGrades.Clear();
            txtLastName.Focus();
        }
        private void UpdateDisplay2()
        {
            dataGridViewStudents.DataSource = null;
            dataGridViewStudents.DataSource = studentsRing.ToArray()
                .Select(s => new
                {
                    s.LastName,
                    s.GroupNumber,
                    GradesString = s.Grades.ToString()
                }).ToArray();
        }
        private void HighlightFoundStudents(Student[] foundStudents)
        {
            foreach (DataGridViewRow row in dataGridViewStudents.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
            }
            foreach (DataGridViewRow row in dataGridViewStudents.Rows)
            {
                if (row.Cells["LastName"].Value is string lastName)
                {
                    bool isFound = foundStudents.Any(s =>
                        s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));
                    if (isFound)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                }
            }
        }
        private void EditStudent(int index)
        {
            Student student = studentsRing.ToArray()[index];
            txtLastName.Text = student.LastName;
            txtGroupNumber.Text = student.GroupNumber;
            txtGrades.Text = student.Grades.ToString();
            studentsRing.RemoveAt(index);
        }
        private void btnAdd2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Заполните фамилию и номер группы!");
                    txtLastName.Focus();
                    return;
                }
                string lastName = txtLastName.Text.Trim();
                if (!IsValidName(lastName))
                {
                    MessageBox.Show("Фамилия должна содержать только буквы и может включать одну часть (без пробелов)!");
                    txtLastName.Focus();
                    txtLastName.SelectAll();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtGroupNumber.Text))
                {
                    MessageBox.Show("Введите номер группы!");
                    txtGroupNumber.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtGrades.Text))
                {
                    MessageBox.Show("Введите оценки студента!\nФормат: 5,4,3,2", "Оценки обязательны",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtGrades.Focus();
                    return;
                }
                int[] grades = ParseGrades(txtGrades.Text);
                if (grades.Length == 0)
                {
                    MessageBox.Show("Введите хотя бы одну корректную оценку (от 1 до 5)!\nФормат: 5,4,3,2",
                                   "Некорректные оценки", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtGrades.Focus();
                    txtGrades.SelectAll();
                    return;
                }
                Student student = new Student(
                    txtLastName.Text.Trim(),
                    txtGroupNumber.Text.Trim(),
                    txtGrades.Text.Trim()
                );
                studentsRing.Add(student);
                UpdateDisplay2();
                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
        private bool IsValidName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;
            return name.All(c => char.IsLetter(c) || c == ' ');
        }
        private int[] ParseGrades(string gradesText)
        {
            if (string.IsNullOrWhiteSpace(gradesText))
                return new int[0];
            try
            {
                return gradesText.Split(',')
                    .Select(grade => grade.Trim())
                    .Where(grade => !string.IsNullOrEmpty(grade))
                    .Select(grade =>
                    {
                        if (int.TryParse(grade, out int result) && result >= 1 && result <= 5)
                            return result;
                        throw new FormatException($"Некорректная оценка: {grade}");
                    })
                    .ToArray();
            }
            catch
            {
                return new int[0];
            }
        }
        private void btnSortByName_Click(object sender, EventArgs e)
        {
            studentsRing.Sort(true, false);
            UpdateDisplay2();
            MessageBox.Show("Отсортировано по фамилии!");
        }
        private void btnSortByGroup_Click(object sender, EventArgs e)
        {
            studentsRing.Sort(false, true);
            UpdateDisplay2();
            MessageBox.Show("Отсортировано по группе!");
        }
        private void btnRemoveBad_Click(object sender, EventArgs e)
        {
            int removedCount = studentsRing.RemoveWithBadGrades();
            UpdateDisplay2();
            MessageBox.Show($"Удалено студентов с 3+ плохими оценками: {removedCount}");
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = Microsoft.VisualBasic.Interaction.InputBox(
       "Введите фамилию для поиска:", "Поиск студента");
            if (!string.IsNullOrEmpty(searchText))
            {
                Student[] foundStudents = studentsRing.FindByLastName(searchText);
                if (foundStudents.Length > 0)
                {
                    HighlightFoundStudents(foundStudents);
                    MessageBox.Show($"Найдено студентов: {foundStudents.Length}");
                }
                else
                {
                    MessageBox.Show("Студенты не найдены!");
                }
            }
        }
        private void btnClear2_Click(object sender, EventArgs e)
        {
            studentsRing = new Ring();
            UpdateDisplay2();
            ClearInputFields();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewStudents.CurrentRow != null)
            {
                int index = dataGridViewStudents.CurrentRow.Index;
                EditStudent(index);
            }
            else
            {
                MessageBox.Show("Выберите студента перед редактированием!");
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

public class GradeStack
{
    private GradeNode top;
    private int count;
    private class GradeNode
    {
        public int Grade { get; set; }
        public GradeNode Next { get; set; }

        public GradeNode(int grade)
        {
            Grade = grade;
            Next = null;
        }
    }
    public int Count => count;
    public bool IsEmpty => top == null;
    public void Push(int grade)
    {
        if (grade < 1 || grade > 5)
            throw new ArgumentException("Оценка должна быть от 1 до 5");
        GradeNode newNode = new GradeNode(grade);
        newNode.Next = top;
        top = newNode;
        count++;
    }
    public int Pop()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Стек оценок пуст");
        int grade = top.Grade;
        top = top.Next;
        count--;
        return grade;
    }
    public int Peek()
    {
        if (IsEmpty)
            throw new InvalidOperationException("Стек оценок пуст");
        return top.Grade;
    }
    public int[] ToArray()
    {
        if (IsEmpty)
            return new int[0];
        Stack tempStack1 = new Stack();
        Stack tempStack2 = new Stack();
        int count = 0;
        while (!IsEmpty)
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
    public int CountBadGrades()
    {
        if (IsEmpty)
            return 0;
        int badCount = 0;
        GradeStack tempStack1 = new GradeStack(); 
        GradeStack tempStack2 = new GradeStack(); 
        while (!IsEmpty)
        {
            int grade = Pop();
            if (grade <= 2)
                badCount++;
            tempStack1.Push(grade); 
        }
        while (!tempStack1.IsEmpty)
        {
            int grade = tempStack1.Pop();
            tempStack2.Push(grade);
        }
        while (!tempStack2.IsEmpty)
        {
            Push(tempStack2.Pop());
        }
        return badCount;
    }    
    public void Clear()
    {
        top = null;
        count = 0;
    }        
    public override string ToString()
    {
        return string.Join(", ", ToArray());
    }
    public static GradeStack FromString(string gradesString)
    {
        GradeStack stack = new GradeStack();
        if (!string.IsNullOrWhiteSpace(gradesString))
        {
            string[] parts = gradesString.Split(',');
            foreach (string part in parts)
            {
                if (int.TryParse(part.Trim(), out int grade) && grade >= 1 && grade <= 5)
                {
                    stack.Push(grade);
                }
            }
        }
        return stack;
    }
}

public struct Student
{
    public string LastName { get; set; }
    public string GroupNumber { get; set; }
    public GradeStack Grades { get; set; }
    public Student(string lastName, string groupNumber, GradeStack grades)
    {
        LastName = lastName;
        GroupNumber = groupNumber;
        Grades = grades;
    }
    public Student(string lastName, string groupNumber, string gradesString)
    {
        LastName = lastName;
        GroupNumber = groupNumber;
        Grades = GradeStack.FromString(gradesString);
    }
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
    public Student[] FindByLastName(string searchText)
    {
        if (IsEmpty || string.IsNullOrWhiteSpace(searchText))
            return new Student[0];
        List<Student> result = new List<Student>();
        RingNode current = head;

        do
        {
            string lastName = current.Data.LastName;
            if (lastName.StartsWith(searchText, StringComparison.OrdinalIgnoreCase) ||
                lastName.Contains(searchText, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(current.Data);
            }
            current = current.Next;
        } while (current != head);

        return result.ToArray();
    }
    public void Sort(bool name, bool group)
    {
        if (count <= 1) return;
        bool swapped;
        do
        {
            swapped = false;
            RingNode current = head;
            do
            {
                RingNode next = current.Next;
                if (name)
                {
                    if (string.Compare(current.Data.LastName, next.Data.LastName,
                    StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        SwapData(current, next);
                        swapped = true;
                    }
                }
                if (group)
                {
                    if (string.Compare(current.Data.GroupNumber, next.Data.GroupNumber,
                    StringComparison.OrdinalIgnoreCase) > 0)
                    {
                        SwapData(current, next);
                        swapped = true;
                    }
                }
                current = current.Next;
            } while (current.Next != head);
        } while (swapped);
    }    
    private void SwapData(RingNode node1, RingNode node2)
    {
        Student temp = node1.Data;
        node1.Data = node2.Data;
        node2.Data = temp;
    }
    public int RemoveWithBadGrades()
    {
        if (IsEmpty) return 0;
        List<Student> studentsToKeep = new List<Student>();
        int removedCount = 0;
        RingNode current = head;
        do
        {
            if (current.Data.Grades.CountBadGrades() < 3)
            {
                studentsToKeep.Add(current.Data);
            }
            else
            {
                removedCount++;
            }
            current = current.Next;
        } while (current != head);
        RebuildFromArray(studentsToKeep.ToArray());
        return removedCount;
    }
    private void RebuildFromArray(Student[] students)
    {
        head = null;
        count = 0;
        foreach (Student student in students)
        {
            Add(student);
        }
    }
    private void RemoveNode(RingNode node)
    {
        node.Previous.Next = node.Next;
        node.Next.Previous = node.Previous;
        if (node == head)
            head = head.Next;
        count--;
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
    private RingNode GetNodeAt(int index)
    {
        RingNode current = head;
        for (int i = 0; i < index; i++)
            current = current.Next;
        return current;
    }
    public Student[] ToArray()
    {
        if (IsEmpty)
            return new Student[0];
        Student[] result = new Student[count];
        RingNode current = head;
        int index = 0;
        do
        {
            result[index] = current.Data;
            index++;
            current = current.Next;
        } while (current != head && index < count);
        return result;
    }
}