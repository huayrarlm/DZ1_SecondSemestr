using System.Windows.Forms;

namespace latBookShop
{
    public partial class AddFormBook : Form
    {
        public string NameBook;
        public string Author;
        public string Genre;

        public AddFormBook()
        {
            InitializeComponent();
        }

        public bool DataFromTextBox(out string namebook, out string author, out string genre, out bool discount)
        {
            namebook = null;
            author = null;
            genre = null;
            discount = false;
            if (CheckTextBox())
            {
                namebook = textBoxName.Text;
                author = textBoxAuthor.Text;
                genre = textBoxGenre.Text;
                discount = radioButtonTrue.Checked;
                return true;
            }
            return false;
        }

        public bool CheckTextBox()
        {
            if (string.IsNullOrEmpty(textBoxAuthor.Text) || string.IsNullOrEmpty(textBoxName.Text) || string.IsNullOrEmpty(textBoxGenre.Text))
            {
                return false;
            }
            return true;
        }
    }
}
