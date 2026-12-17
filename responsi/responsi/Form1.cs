using Npgsql;
using System.Data;

namespace ResponsiJunpro
{
    public partial class Form1 : Form
    {
        // GANTI Password dan Database sesuai komputer yang dipakai
        private NpgsqlConnection conn;
        string connstring = "Host=localhost;Port=5432;Username=postgres;Password=r1722007;Database=responsi";
        public DataTable dt;
        public static NpgsqlCommand cmd;
        private string sql = null;
        private DataGridViewRow r;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            conn = new NpgsqlConnection(connstring);
            try
            {
                // Isi ComboBox dari tabel induk (proyek)
                conn.Open();
                cmd = new NpgsqlCommand("select id_proyek, nama_proyek from proyek order by id_proyek", conn);
                DataTable dp = new DataTable();
                dp.Load(cmd.ExecuteReader());
                cbProyek.DataSource = dp;
                cbProyek.DisplayMember = "nama_proyek";
                cbProyek.ValueMember = "id_proyek";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Koneksi FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                conn.Close();
            }
            btnLoad.PerformClick();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                dgvData.DataSource = null;
                sql = "select * from st_select()";
                cmd = new NpgsqlCommand(sql, conn);
                dt = new DataTable();
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
                dgvData.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                // objek OOP: validasi nama & angka terjadi di property class Developer
                Developer dev = new Developer(tbNama.Text, int.Parse(tbFitur.Text));

                conn.Open();
                sql = "select * from st_insert(:_nama, :_fitur, :_id_proyek)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_nama", dev.Nama);
                cmd.Parameters.AddWithValue("_fitur", dev.Fitur);
                cmd.Parameters.AddWithValue("_id_proyek", Convert.ToInt32(cbProyek.SelectedValue));
                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil diinput\n" + dev.Info(), "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    conn.Close();
                    btnLoad.PerformClick();
                    tbNama.Text = tbFitur.Text = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Insert FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                r = dgvData.Rows[e.RowIndex];
                tbNama.Text = r.Cells["_nama_dev"].Value.ToString();
                tbFitur.Text = r.Cells["_fitur_selesai"].Value.ToString();
                cbProyek.SelectedValue = r.Cells["_id_proyek"].Value;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Mohon pilih baris data yang akan diupdate", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Developer dev = new Developer(tbNama.Text, int.Parse(tbFitur.Text));

                conn.Open();
                sql = "select * from st_update(:_id, :_nama, :_fitur, :_id_proyek)";
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("_id", Convert.ToInt32(r.Cells["_id_dev"].Value));
                cmd.Parameters.AddWithValue("_nama", dev.Nama);
                cmd.Parameters.AddWithValue("_fitur", dev.Fitur);
                cmd.Parameters.AddWithValue("_id_proyek", Convert.ToInt32(cbProyek.SelectedValue));
                if ((int)cmd.ExecuteScalar() == 1)
                {
                    MessageBox.Show("Data berhasil diupdate", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    conn.Close();
                    btnLoad.PerformClick();
                    tbNama.Text = tbFitur.Text = null;
                    r = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Update FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Mohon pilih baris data yang akan dihapus", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show("Apakah benar ingin menghapus " + r.Cells["_nama_dev"].Value.ToString() + "?",
                    "Hapus data terkonfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    conn.Open();
                    sql = "select * from st_delete(:_id)";
                    cmd = new NpgsqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("_id", Convert.ToInt32(r.Cells["_id_dev"].Value));
                    if ((int)cmd.ExecuteScalar() == 1)
                    {
                        MessageBox.Show("Data berhasil dihapus", "Well Done!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        conn.Close();
                        btnLoad.PerformClick();
                        tbNama.Text = tbFitur.Text = null;
                        r = null;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Delete FAIL!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
    }
}
