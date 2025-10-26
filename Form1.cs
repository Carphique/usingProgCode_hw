using System.Runtime.InteropServices;

namespace usingProgCode_hw
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Імпорт функцій з Windows API
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern bool SetWindowText(IntPtr hWnd, string lpString);

        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll")]
        public static extern bool Beep(int frequency, int duration);

        [DllImport("user32.dll")]
        public static extern bool MessageBeep(uint type);

        const uint WM_CLOSE = 0x0010;

        // Завдання 1
        private void buttonTask1_Click(object sender, EventArgs e)
        {
            MessageBox(IntPtr.Zero, "Мене звати Єлизавета Щербатюк", "Про мене", 0);
            MessageBox(IntPtr.Zero, "Я навчаюся на курсі 'Системне програмування'", "Навчання", 0);
            MessageBox(IntPtr.Zero, "Мені подобається C#!!!!", "Хобі", 0);
        }

        // Завдання 2
        private void buttonTask2_Click(object sender, EventArgs e)
        {
            string title = this.Text; // поточний заголовок форми
            IntPtr hWnd = FindWindow(null, title);

            if (hWnd == IntPtr.Zero)
            {
                MessageBox(IntPtr.Zero, "Вікно не знайдено!", "Помилка", 0);
                return;
            }

            string choice = Microsoft.VisualBasic.Interaction.InputBox(
                "Оберіть дію:\n1 - змінити заголовок\n2 - закрити вікно\n3 - блимаючий ефект",
                "Завдання 2", "1");

            switch (choice)
            {
                case "1":
                    string newTitle = Microsoft.VisualBasic.Interaction.InputBox(
                        "Введіть новий заголовок:", "Новий заголовок", "Моє нове вікно");
                    SetWindowText(hWnd, newTitle);
                    break;

                case "2":
                    PostMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    break;

                case "3":
                    for (int i = 0; i < 5; i++)
                    {
                        SetWindowText(hWnd, "✨ " + title + " ✨");
                        Thread.Sleep(300);
                        SetWindowText(hWnd, title);
                        Thread.Sleep(300);
                    }
                    break;
            }
        }

        // Завдання 3
        private void buttonTask3_Click(object sender, EventArgs e)
        {
            Beep(500, 300);
            Thread.Sleep(200);
            Beep(700, 300);
            Thread.Sleep(200);
            Beep(900, 300);

            Thread.Sleep(400);
            MessageBeep(0xFFFFFFFF);

            MessageBox(IntPtr.Zero, "Звукові сигнали відтворено!", "Завдання 3", 0);
        }
    }
}
