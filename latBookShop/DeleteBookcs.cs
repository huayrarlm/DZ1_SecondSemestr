using System;
using System.Windows.Forms;

namespace latBookShop
{
    public partial class DeleteBookcs : Form
    {
        public DeleteBookcs()
        {
            InitializeComponent();
        }
        public bool DataFromTextBox(out long id)
        {
            if (CheckTextBox())
            {
                id = Convert.ToInt32(textBox1.Text);
                return true;
            }
            id = 0;
            return false;
        }

        public bool CheckTextBox()
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                return false;
            }
            return true;
        }
    }
}
