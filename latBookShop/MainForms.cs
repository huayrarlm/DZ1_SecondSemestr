using BookStore.Classes;
using System;
using System.Data;
using System.Windows.Forms;

namespace latBookShop
{
    public partial class Form1 : Form
    {
        Library library = new Library();
        public Form1()
        {
            InitializeComponent();
            mainFormDataload();
        }


        private void mainFormDataload()
        {
            library.ImportDataFromFile();

            DataTable table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Discount", typeof(bool));

            foreach(Book book in library.BooksList)
            {
                table.Rows.Add(book.Id, book.NameBook, library.AuthorsDictionary[book.AuthorId].LastFirstName, library.GenresDictionary[book.GenresId].Type, book.Discount);
            }
            dataGridView1.DataSource = table;
        }

        private void mainFormDateUpdate()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Id", typeof(int));
            table.Columns.Add("Name", typeof(string));
            table.Columns.Add("Author", typeof(string));
            table.Columns.Add("Genre", typeof(string));
            table.Columns.Add("Discount", typeof(bool));

            foreach (Book book in library.BooksList)
            {
                table.Rows.Add(book.Id, book.NameBook, library.AuthorsDictionary[book.AuthorId].LastFirstName, library.GenresDictionary[book.GenresId].Type, book.Discount);
            }
            dataGridView1.DataSource = table;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                textBox3.Text = selectedRow.Cells["Name"].Value.ToString();
                textBox2.Text = selectedRow.Cells["Author"].Value.ToString();
                textBox1.Text = selectedRow.Cells["Genre"].Value.ToString();

                if (bool.TryParse(selectedRow.Cells["Discount"].Value.ToString(), out bool boolValueButton))
                {
                    if (boolValueButton)
                    {
                        radioButton1.Checked = true;
                        radioButton2.Checked = false;
                    }
                    else
                    {
                        radioButton1.Checked = false;
                        radioButton2.Checked = true;
                    }
                }
                return;
            }
        }

        private void выйтиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteBookcs delForm = new DeleteBookcs();
            DialogResult ValueShowDialog = delForm.ShowDialog();
            if (ValueShowDialog == DialogResult.OK && delForm.DataFromTextBox(out long id))
            {
                library.DeleteBookList(id);
                mainFormDateUpdate();
            }
            else if (delForm.CheckTextBox() == false & ValueShowDialog == DialogResult.OK)
            {
                MessageBox.Show("Необходимо заполнить все поля.");
            }
        }

        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                int bookId = Convert.ToInt32(selectedRow.Cells["Id"].Value);

                EditFormBook editForm = new EditFormBook();
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    editForm.DataFromTextBox(out string namebook, out string author, out string genre, out bool discount);
                    library.ChangeBookList(bookId, namebook, author, genre, discount);
                    mainFormDateUpdate();
                }
            }
        }

        private void файлToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddFormBook addForm = new AddFormBook();
            DialogResult ValueShowDialog = addForm.ShowDialog();
            if (ValueShowDialog == DialogResult.OK && addForm.DataFromTextBox(out string namebook, out string author, out string genre, out bool discount))
            {
                library.AddBookList(namebook, author, genre, discount);
                mainFormDateUpdate();
            }
            else if (ValueShowDialog == DialogResult.OK & addForm.CheckTextBox() == false)
            {
                MessageBox.Show("Необходимо заполнить все поля.");
            }
        }
    }
}
