using System;
using System.Windows.Forms;
namespace ktshkaForms
{
public partial class Form1 : Form
{
private TabControl _tabControl;
private TabPage _tabPage1;
private TabPage _tabPage2;
private TabPage _tabPage3;
private Label _label1;
private Label _label2;
private Label _label3;
private RadioButton _radioButton1;
private RadioButton _radioButton2;
private RadioButton _radioButton3;
private Button _button1;
private CheckBox _checkBox1;
private CheckBox _checkBox2;
private CheckBox _checkBox3;
private CheckBox _checkBox4;
private Button _button2;
private TextBox _textBox1;
private Button _button3;
private CheckAns _checkAns = new CheckAns();

public Form1()
{
    InitializeComponent();
    FormWithQuestions();
}

private void FormWithQuestions()
{
    _tabControl = new TabControl();
    _tabControl.Size = new Size(400, 400);
    _tabPage1 = new TabPage("Вопрос 1");
    _tabPage2 = new TabPage("Вопрос 2");
    _tabPage3 = new TabPage("Вопрос 3");
    Question1();
    _tabControl.TabPages.Add(_tabPage1);
    Question2();
    _tabControl.TabPages.Add(_tabPage2);
    Question3();
    _tabControl.TabPages.Add(_tabPage3);
    this.Controls.Add(_tabControl);
}

private void Question1()
{
    _label1 = new Label();
    _label1.Text = "На каком языке программирования пишутся WinForms?";
    _label1.AutoSize = true;

    _radioButton1 = new RadioButton();
    _radioButton1.Text = "C++";
    _radioButton1.Location = new Point(0, 30);
    _radioButton1. AutoSize = true;
    _radioButton2 = new RadioButton();
    _radioButton2.Text = "C";
    _radioButton2. AutoSize = true;
    _radioButton2.Location = new Point(0, 50);
    _radioButton3 = new RadioButton();
    _radioButton3.Text = "C#";
    _radioButton3. AutoSize = true;
    _radioButton3.Location = new Point(0, 70);

    _button1 = new Button();
    _button1.Text = "Ответить";
    _button1.Location = new Point(0, 100);
    _button1.AutoSize = true;

    _button1.Click += (s, e) =>
    {
        string answer1 = _radioButton3.Checked ? "C#" : "Неверный ответ";
        _checkAns.CheckAnsQuestion1(answer1);
        _tabControl.SelectedTab = _tabPage2;
    };

    _tabPage1.Controls.Add(_label1);
    _tabPage1.Controls.Add(_radioButton1);
    _tabPage1.Controls.Add(_radioButton2);
    _tabPage1.Controls.Add(_radioButton3);
    _tabPage1.Controls.Add(_button1);
}

private void Question2()
{
    _label2 = new Label();
    _label2.Text = "Что из перечисленного элементы WinForm?";
    _label2.AutoSize = true;

    _checkBox1 = new CheckBox();
    _checkBox1.Text = "Button";
    _checkBox1.Location = new Point(0, 30);
    _checkBox1.AutoSize = true;
    _checkBox2 = new CheckBox();
    _checkBox2.Text = "int";
    _checkBox2.Location = new Point(0, 60);
    _checkBox2.AutoSize = true;
    _checkBox3 = new CheckBox();
    _checkBox3.Text = "RadioButton";
    _checkBox3.Location = new Point(0, 90);
    _checkBox3.AutoSize = true;
    _checkBox4 = new CheckBox();
    _checkBox4.Text = "string";
    _checkBox4.Location = new Point(0, 120);
    _checkBox4.AutoSize = true;

    _button2 = new Button();
    _button2.Text = "Ответить";
    _button2.Location = new Point(0, 150);
    _button2.AutoSize = true;

    _button2.Click += (s, e) =>
    {
        string answer2 = (_checkBox1.Checked && !_checkBox2.Checked && _checkBox3.Checked && !_checkBox4.Checked) ? "Верный ответ" : "Неверный ответ";
        _checkAns.CheckAnsQuestion2(answer2);
        _tabControl.SelectedTab = _tabPage3;
    };

    _tabPage2.Controls.Add(_label2);
    _tabPage2.Controls.Add(_checkBox1);
    _tabPage2.Controls.Add(_checkBox2);
    _tabPage2.Controls.Add(_checkBox3);
    _tabPage2.Controls.Add(_checkBox4);
    _tabPage2.Controls.Add(_button2);
}

private void Question3()
{
    _label3 = new Label();
    _label3.Text = "Как создать WinForm через терминал?";
    _label3.AutoSize = true;

    _textBox1 = new TextBox();
    _textBox1.Location = new Point(0, 30);
    _textBox1.Size = new Size(200, 50);

    _button3 = new Button();
    _button3.Text = "Ответить";
    _button3.Location = new Point(0, 60);
    _button3.AutoSize = true;

    _button3.Click += (s, e) =>
        {
            string correctAns = "dotnet new winforms -o";
            string answer3 = _textBox1.Text == correctAns ? correctAns : "Неверный ответ";
            _checkAns.CheckAnsQuestion3(answer3);
            string result = _checkAns.Result();
            MessageBox.Show(result, "Результаты теста");
        };

        _tabPage3.Controls.Add(_label3);
        _tabPage3.Controls.Add(_textBox1);
        _tabPage3.Controls.Add(_button3);
    }
}
}