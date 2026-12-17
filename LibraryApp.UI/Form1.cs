using System;
using System.Windows.Forms;
using LibraryApp.Business;
using LibraryApp.Entities;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        BookService bookService = new BookService();
        AuthorService authorService = new AuthorService();
        int secilenBookId = 0;

        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            dgvBooks.CellClick += dgvBooks_CellClick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MuellifleriYukle();
            KitablariYukle();
        }

        private void MuellifleriYukle()
        {
            cmbAuthor.DataSource = authorService.GetAll();
            cmbAuthor.DisplayMember = "FullName";
            cmbAuthor.ValueMember = "AuthorId";
        }

        private void KitablariYukle()
        {
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = bookService.GetAll();
        }

        private void Temizle()
        {
            txtTitle.Clear();
            txtYear.Clear();
            txtPrice.Clear();
            secilenBookId = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    !int.TryParse(txtYear.Text, out int year) ||
                    !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Məlumatları düzgün daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Book book = new Book
                {
                    Title = txtTitle.Text,
                    PublishYear = year,
                    Price = price,
                    AuthorId = Convert.ToInt32(cmbAuthor.SelectedValue)
                };

                bookService.Add(book);
                KitablariYukle();
                Temizle();
                MessageBox.Show("Kitab əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBooks.Rows[e.RowIndex];
                secilenBookId = Convert.ToInt32(row.Cells["BookId"].Value);
                txtTitle.Text = row.Cells["Title"].Value.ToString();
                txtYear.Text = row.Cells["PublishYear"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                cmbAuthor.SelectedValue = Convert.ToInt32(row.Cells["AuthorId"].Value);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (secilenBookId == 0)
                {
                    MessageBox.Show("Cədvəldən kitab seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTitle.Text) ||
                    !int.TryParse(txtYear.Text, out int year) ||
                    !decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Məlumatları düzgün daxil edin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Book book = new Book
                {
                    BookId = secilenBookId,
                    Title = txtTitle.Text,
                    PublishYear = year,
                    Price = price,
                    AuthorId = Convert.ToInt32(cmbAuthor.SelectedValue)
                };

                bookService.Update(book);
                KitablariYukle();
                Temizle();
                MessageBox.Show("Kitab yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (secilenBookId == 0)
                {
                    MessageBox.Show("Silmək üçün kitab seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult cavab = MessageBox.Show("Bu kitabı silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (cavab == DialogResult.Yes)
                {
                    bookService.Delete(secilenBookId);
                    KitablariYukle();
                    Temizle();
                    MessageBox.Show("Kitab silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}