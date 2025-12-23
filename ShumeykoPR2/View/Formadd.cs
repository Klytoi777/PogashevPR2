using ShumeykoPR2.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace ShumeykoPR2.View
{
    public partial class Formadd : Form
    {
        public Formadd()
        {
            InitializeComponent();
        }
        private string Pic_Name;
        private List<Table_Motorbike> motorbikes = FormShowMot.DB.Table_Motorbike.ToList();
        private void buttonAdd_Click(object sender, EventArgs e)
        {

            #region Проверка 

            if (string.IsNullOrEmpty(textBoModel.Text) && string.IsNullOrEmpty(textBoModel.Text)) {MessageBox.Show("Заполните все поля  Модель и Марка ! "); return;}
            if (!File.Exists(Pic_Name)) { MessageBox.Show("Невозможно найти файл "); return; }

            try
            {
                Convert.ToInt32(textBoxHorspower.Text);
                Convert.ToInt32(textBoxMileage.Text);
            }
            catch (Exception) { MessageBox.Show("В полях Л/C и Пробег, могут быть только целочисленный данные"); return; }

            try
            {
                Convert.ToSingle(textBoxPrice.Text);
            }
            catch (Exception) { MessageBox.Show("В поле Цена могут быть только целочисленный данные"); return; }

            #endregion;
          
            Table_Motorbike NMotorbike = new Table_Motorbike();
            NMotorbike.ID = Flplus1();
            NMotorbike.Brand = textBoxBrand.Text;
            NMotorbike.Model = textBoModel.Text;
            NMotorbike.Price = Convert.ToSingle(textBoxPrice.Text);
            NMotorbike.Horsepower = Convert.ToInt32(textBoxHorspower.Text);
            NMotorbike.Mileage = Convert.ToInt32(textBoxMileage.Text);

            string basePath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Pictures"
                    );

            NMotorbike.Picture = $@"{Flplus1()}{Path.GetExtension(Pic_Name)}";                         
            File.Copy(Pic_Name, Path.Combine(basePath, $@"{Flplus1()}{Path.GetExtension(Pic_Name)}"));

            try
            {
                FormShowMot.DB.Table_Motorbike.Add(NMotorbike);
                FormShowMot.DB.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            finally
            {
                MessageBox.Show("Данные удачнно добавленны");
                FormShowMot form = new FormShowMot();
                form.Show();
                this.Close();  
            }
        }
        private void buttonBack_Click(object sender, EventArgs e)
        {
            FormShowMot form = new FormShowMot();
            form.Visible = true;
            this.Close();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Файлы изображения (*.bmp;*.jpg;*.png)|*.bmp;*.jpg;*.png|Все файлы (*.*)|*.*";
            DialogResult result  = openFileDialog.ShowDialog(); 
            if(DialogResult.OK == result) 
            {
             Pic_Name = openFileDialog.FileName;
             pictureBox1.Image = Image.FromFile(openFileDialog.FileName);   
            }
        }
        private int Flplus1()
        {
            int max = 0;
            foreach (Table_Motorbike motorbike in motorbikes)
                if(max < motorbike.ID) max = motorbike.ID;
                return ++max;
            
        }
        private void textBoxPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',') e.Handled = true;
        }
        private void textBoxHorspowerMileage_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (!Char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != ',') e.Handled = true;
        }

    }
}
