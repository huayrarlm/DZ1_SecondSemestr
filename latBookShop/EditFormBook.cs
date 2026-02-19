using System.Windows.Forms;

namespace latBookShop
{
    public partial class EditFormBook : Form
    {
        public string NameBook;
        public string Author;
        public string Genre;
        public EditFormBook()
        {
            InitializeComponent();
        }

        public bool DataFromTextBox(out string namebook, out string author, out string genre, out bool discount)
        {
            namebook = textBox2.Text;
            author = textBox1.Text;
            genre = textBox3.Text;
            discount = radioButton1.Checked;
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                return false;
            }
            return true;
        }
    }
}
