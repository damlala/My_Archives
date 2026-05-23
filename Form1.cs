using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System;
using System.Data;
namespace My_Archives
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // Data Source=localhost;Initial Catalog=MyArchive;Integrated Security=True;Encrypt=False;Trust Server Certificate=True
        int colorIndex = 0;
        SqlConnection connection = new SqlConnection(@"Data Source=localhost;Initial Catalog=MyArchive;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");
        void Films()
        {
            try
            {
                // Önceki bağlantı kalıntılarını ve eski kolonları temizle
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();

                // Otomatik kolon oluşturmayı kodla kesin olarak aktif et
                dataGridView1.AutoGenerateColumns = true;

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM TBLFILMS", connection);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                // Eğer SQL tarafında gizli bir hata varsa ekrana mesaj fırlatsın, görelim
                MessageBox.Show("Veritabanı Hatası: " + ex.Message);
            }
        }
      

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void webBrowser1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private async void Form1_Load_1(object sender, EventArgs e)
        {
            Films();
            await webView21.EnsureCoreWebView2Async(null);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            connection.Open();
            SqlCommand command = new SqlCommand("INSERT INTO TBLFILMS (NAME,CATEGORY,LINK) VALUES (@P1,@P2,@P3)", connection);
            command.Parameters.AddWithValue("@P1", TxtFilmName.Text);
            command.Parameters.AddWithValue("@P2", TxtCategory.Text);
            command.Parameters.AddWithValue("@P3", TxtLink.Text);
            command.ExecuteNonQuery();
            connection.Close();
            MessageBox.Show("Added to film list.","Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Films();
        }

        private void groupBox4_Enter_1(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int selected = dataGridView1.SelectedCells[0].RowIndex;
            string link = dataGridView1.Rows[selected].Cells[3].Value.ToString();

            // Motor hazır mı kontrol
            if (webView21.CoreWebView2 != null)
            {
                webView21.CoreWebView2.Navigate(link);
            }
            else
            {
                // Eğer henüz hazır değilse standart metotla tetikle
                webView21.Source = new Uri(link);
            }
        }

        private void BtnUs_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This project is developed by Damla Öztürk", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BtnColorChange_Click(object sender, EventArgs e)
        {
            System.Drawing.Color[] colors = new System.Drawing.Color[]
        {
        System.Drawing.Color.IndianRed,
        System.Drawing.Color.DarkSeaGreen,
        System.Drawing.Color.SteelBlue,
        System.Drawing.Color.LightCoral,
        System.Drawing.Color.CadetBlue,
        System.Drawing.Color.SlateGray,
        System.Drawing.Color.PeachPuff,
        System.Drawing.Color.MediumAquamarine,
        System.Drawing.Color.Thistle,
        System.Drawing.Color.RosyBrown
        };
            this.BackColor = colors[colorIndex];
            colorIndex = (colorIndex + 1) % colors.Length;
        }

        private void BtnFullScreen_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
            {
                this.FormBorderStyle = FormBorderStyle.None; // Kenarlıkları ve üst barı gizle
                this.WindowState = FormWindowState.Maximized; // Ekranı kapla
            }
            // Eğer zaten tam ekrandaysa eski haline döndür
            else if (this.WindowState == FormWindowState.Maximized)
            {
                this.FormBorderStyle = FormBorderStyle.Sizable; // Kenarlıkları geri getir
                this.WindowState = FormWindowState.Normal; // Normal boyuta çek
            }
        }
    }
    }
