using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace OS_PageReplacementSim_65130350_TDC
{
    public partial class Form1 : Form
    {
        // --- BẢNG MÀU HIỆN ĐẠI ---
        private Color colorPrimary = Color.FromArgb(52, 152, 219);
        private Color colorHover = Color.FromArgb(41, 128, 185);
        private Color colorError = Color.FromArgb(231, 76, 60);
        private Color colorBg = Color.White;
        private Color colorText = Color.FromArgb(44, 62, 80);

        public Form1()
        {
            InitializeComponent();
            SetupInterface();
        }

        // --- CẤU HÌNH GIAO DIỆN (ĐÃ CHỈNH SỬA KÍCH THƯỚC TO HƠN) ---
        private void SetupInterface()
        {
            // 1. Tăng kích thước Form cho rộng rãi
            this.Text = "Mô Phỏng Thay Thế Trang";
            this.BackColor = colorBg;
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            // Tăng chiều rộng lên 1100, chiều cao lên 650
            this.Size = new Size(1100, 650);

            // 2. Định vị lại các thành phần Input cho ra giữa (Căn theo chiều rộng 1100)
            int centerX = this.ClientSize.Width / 2;

            // Dòng 1: Label + NumFrames
            label1.Location = new Point(centerX - 180, 30); // Dời sang trái chút
            StyleLabel(label1);

            numFrames.Location = new Point(centerX + 10, 28);
            numFrames.Size = new Size(120, 30);
            StyleInput(numFrames);

            // Dòng 2: Label + TextBox
            label2.Location = new Point(centerX - 250, 75);
            StyleLabel(label2);

            txtRefString.Location = new Point(centerX + 10, 73);
            txtRefString.Size = new Size(250, 30); // Kéo dài ô nhập chuỗi
            StyleInput(txtRefString);

            // Dòng 3: Button + ComboBox
            btnSimulate.Size = new Size(200, 40); // TĂNG KÍCH THƯỚC NÚT (Để chứa đủ chữ)
            btnSimulate.Location = new Point(centerX - 210, 120);
            btnSimulate.Text = "CHẠY MÔ PHỎNG";
            btnSimulate.FlatStyle = FlatStyle.Flat;
            btnSimulate.BackColor = colorPrimary;
            btnSimulate.ForeColor = Color.White;
            btnSimulate.Font = new Font("Segoe UI", 11, FontStyle.Bold); // Chữ to hơn
            btnSimulate.Cursor = Cursors.Hand;
            btnSimulate.FlatAppearance.BorderSize = 0;

            // Hiệu ứng hover
            btnSimulate.MouseEnter += (s, e) => btnSimulate.BackColor = colorHover;
            btnSimulate.MouseLeave += (s, e) => btnSimulate.BackColor = colorPrimary;

            cboAlgorithm.Size = new Size(180, 32); // ComboBox to hơn
            cboAlgorithm.Location = new Point(centerX + 10, 125);
            StyleInput(cboAlgorithm);
            cboAlgorithm.DropDownStyle = ComboBoxStyle.DropDownList;
            if (cboAlgorithm.Items.Count > 0) cboAlgorithm.SelectedIndex = 0;

            // 3. Cấu hình Bảng kết quả (DataGridView)
            dgvResult.BackgroundColor = Color.WhiteSmoke;
            dgvResult.BorderStyle = BorderStyle.None;
            dgvResult.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvResult.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Header
            dgvResult.EnableHeadersVisualStyles = false;
            dgvResult.ColumnHeadersDefaultCellStyle.BackColor = colorPrimary;
            dgvResult.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvResult.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvResult.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResult.ColumnHeadersHeight = 45;

            // Rows
            dgvResult.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvResult.DefaultCellStyle.SelectionBackColor = Color.FromArgb(236, 240, 241);
            dgvResult.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvResult.RowTemplate.Height = 35;
            dgvResult.AllowUserToAddRows = false;

            // --- QUAN TRỌNG: Tăng kích thước hiển thị ---
            dgvResult.RowHeadersWidth = 100; // Tăng lề trái để hiện đủ chữ "Khung 1"
            dgvResult.Location = new Point(30, 190); // Cách lề trái 30px
            dgvResult.Size = new Size(1020, 350); // Bảng rộng gần hết Form
            dgvResult.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // Label Kết quả
            lblPageFaults.Font = new Font("Segoe UI", 13, FontStyle.Bold); // Chữ kết quả to hơn nữa
            lblPageFaults.ForeColor = colorError;
            lblPageFaults.AutoSize = true;

            // Đặt vị trí
            lblPageFaults.Location = new Point(dgvResult.Left, dgvResult.Bottom + 20);
        }

        private void StyleLabel(Label lbl)
        {
            lbl.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lbl.ForeColor = colorText;
            lbl.AutoSize = true;
        }
        private void StyleInput(Control ctrl)
        {
            ctrl.Font = new Font("Segoe UI", 11);
            ctrl.BackColor = Color.White;
        }

        // --- LOGIC XỬ LÝ (Giữ nguyên như cũ) ---
        private void btnSimulate_Click(object sender, EventArgs e)
        {
            lblPageFaults.Text = "";

            int framesCount = (int)numFrames.Value;
            string inputStr = txtRefString.Text.Trim();

            if (framesCount <= 0) { MessageBox.Show("Số khung trang phải > 0", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (string.IsNullOrEmpty(inputStr)) { MessageBox.Show("Nhập chuỗi tham chiếu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            int[] pages;
            try { pages = inputStr.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(n => int.Parse(n)).ToArray(); }
            catch { MessageBox.Show("Dữ liệu lỗi! Chỉ nhập số và khoảng trắng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }

            string algo = cboAlgorithm.SelectedItem != null ? cboAlgorithm.SelectedItem.ToString() : "FIFO";
            SimulationResult result = new SimulationResult();

            switch (algo)
            {
                case "FIFO": result = RunFIFO(framesCount, pages); break;
                case "OPT": result = RunOPT(framesCount, pages); break;
                case "LRU": result = RunLRU(framesCount, pages); break;
                case "Second Chance": result = RunSecondChance(framesCount, pages); break;
            }

            RenderResult(result, framesCount, pages);
        }

        // --- CẤU TRÚC & THUẬT TOÁN ---
        public class SimulationResult
        {
            public List<int[]> Steps { get; set; } = new List<int[]>();
            public bool[] IsPageFault { get; set; }
            public int TotalPageFaults { get; set; }
            public int[] FaultIndex { get; set; }
        }

        private SimulationResult RunFIFO(int frameCount, int[] pages)
        {
            var res = new SimulationResult { IsPageFault = new bool[pages.Length], FaultIndex = new int[pages.Length] };
            int[] memory = Enumerable.Repeat(-1, frameCount).ToArray();
            Queue<int> q = new Queue<int>();
            for (int i = 0; i < pages.Length; i++)
            {
                int page = pages[i]; bool hit = memory.Contains(page); res.IsPageFault[i] = !hit; res.FaultIndex[i] = -1;
                if (!hit)
                {
                    res.TotalPageFaults++;
                    if (q.Count < frameCount) { for (int j = 0; j < frameCount; j++) if (memory[j] == -1) { memory[j] = page; q.Enqueue(page); res.FaultIndex[i] = j; break; } }
                    else { int val = q.Dequeue(); int idx = Array.IndexOf(memory, val); memory[idx] = page; q.Enqueue(page); res.FaultIndex[i] = idx; }
                }
                res.Steps.Add((int[])memory.Clone());
            }
            return res;
        }

        private SimulationResult RunOPT(int frameCount, int[] pages)
        {
            var res = new SimulationResult { IsPageFault = new bool[pages.Length], FaultIndex = new int[pages.Length] };
            int[] memory = Enumerable.Repeat(-1, frameCount).ToArray();
            for (int i = 0; i < pages.Length; i++)
            {
                int page = pages[i]; bool hit = memory.Contains(page); res.IsPageFault[i] = !hit; res.FaultIndex[i] = -1;
                if (!hit)
                {
                    res.TotalPageFaults++; int empty = Array.IndexOf(memory, -1);
                    if (empty != -1) { memory[empty] = page; res.FaultIndex[i] = empty; }
                    else
                    {
                        int farthest = -1, victim = -1;
                        for (int m = 0; m < frameCount; m++)
                        {
                            int next = -1; for (int k = i + 1; k < pages.Length; k++) if (pages[k] == memory[m]) { next = k; break; }
                            if (next == -1) { victim = m; break; }
                            if (next > farthest) { farthest = next; victim = m; }
                        }
                        memory[victim] = page; res.FaultIndex[i] = victim;
                    }
                }
                res.Steps.Add((int[])memory.Clone());
            }
            return res;
        }

        private SimulationResult RunLRU(int frameCount, int[] pages)
        {
            var res = new SimulationResult { IsPageFault = new bool[pages.Length], FaultIndex = new int[pages.Length] };
            int[] memory = Enumerable.Repeat(-1, frameCount).ToArray();
            List<int> tracker = new List<int>();
            for (int i = 0; i < pages.Length; i++)
            {
                int page = pages[i]; bool hit = memory.Contains(page); res.IsPageFault[i] = !hit; res.FaultIndex[i] = -1;
                if (hit) { tracker.Remove(page); tracker.Add(page); }
                else
                {
                    res.TotalPageFaults++;
                    if (tracker.Count < frameCount) { for (int j = 0; j < frameCount; j++) if (memory[j] == -1) { memory[j] = page; res.FaultIndex[i] = j; break; } }
                    else { int lru = tracker[0]; tracker.RemoveAt(0); int idx = Array.IndexOf(memory, lru); memory[idx] = page; res.FaultIndex[i] = idx; }
                    tracker.Add(page);
                }
                res.Steps.Add((int[])memory.Clone());
            }
            return res;
        }

        private SimulationResult RunSecondChance(int frameCount, int[] pages)
        {
            var res = new SimulationResult { IsPageFault = new bool[pages.Length], FaultIndex = new int[pages.Length] };
            int[] memory = Enumerable.Repeat(-1, frameCount).ToArray();
            bool[] refBit = new bool[frameCount]; int ptr = 0;
            for (int i = 0; i < pages.Length; i++)
            {
                int page = pages[i]; int idx = Array.IndexOf(memory, page); bool hit = (idx != -1); res.IsPageFault[i] = !hit; res.FaultIndex[i] = -1;
                if (hit) refBit[idx] = true;
                else
                {
                    res.TotalPageFaults++;
                    while (true)
                    {
                        if (memory[ptr] == -1) { memory[ptr] = page; refBit[ptr] = false; res.FaultIndex[i] = ptr; ptr = (ptr + 1) % frameCount; break; }
                        if (refBit[ptr]) { refBit[ptr] = false; ptr = (ptr + 1) % frameCount; }
                        else { memory[ptr] = page; refBit[ptr] = false; res.FaultIndex[i] = ptr; ptr = (ptr + 1) % frameCount; break; }
                    }
                }
                res.Steps.Add((int[])memory.Clone());
            }
            return res;
        }

        private void RenderResult(SimulationResult res, int frames, int[] pages)
        {
            dgvResult.Rows.Clear(); dgvResult.Columns.Clear();

            // Tính toán độ rộng cột dựa trên số lượng dữ liệu
            // Nếu ít cột thì giãn rộng ra cho đẹp
            int colWidth = pages.Length < 15 ? 60 : 45;

            for (int i = 0; i < pages.Length; i++)
            {
                dgvResult.Columns.Add($"Col{i}", pages[i].ToString());
                dgvResult.Columns[i].Width = colWidth;
            }
            for (int i = 0; i < frames; i++) { dgvResult.Rows.Add(); dgvResult.Rows[i].HeaderCell.Value = $"Khung {i + 1}"; }
            dgvResult.Rows.Add(); dgvResult.Rows[frames].HeaderCell.Value = "Trạng thái";

            for (int step = 0; step < pages.Length; step++)
            {
                int[] memState = res.Steps[step];
                for (int f = 0; f < frames; f++)
                {
                    if (memState[f] != -1) dgvResult.Rows[f].Cells[step].Value = memState[f];
                    if (res.IsPageFault[step] && res.FaultIndex[step] == f)
                    {
                        dgvResult.Rows[f].Cells[step].Style.BackColor = Color.FromArgb(255, 235, 238);
                        dgvResult.Rows[f].Cells[step].Style.ForeColor = colorError;
                        dgvResult.Rows[f].Cells[step].Style.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                }
                if (res.IsPageFault[step])
                {
                    dgvResult.Rows[frames].Cells[step].Value = "MISS";
                    dgvResult.Rows[frames].Cells[step].Style.ForeColor = colorError;
                    dgvResult.Rows[frames].Cells[step].Style.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else
                {
                    dgvResult.Rows[frames].Cells[step].Value = "HIT";
                    dgvResult.Rows[frames].Cells[step].Style.ForeColor = Color.Green;
                }
            }
            double rate = (double)res.TotalPageFaults / pages.Length * 100;
            lblPageFaults.Text = $"📊 Tổng số lỗi trang (Page Faults): {res.TotalPageFaults}  |  Tỷ lệ lỗi: {rate:F1}%";
            lblPageFaults.Location = new Point(dgvResult.Left, dgvResult.Bottom + 20);
        }
    }
}