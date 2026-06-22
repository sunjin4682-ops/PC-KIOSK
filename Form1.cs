using System.Diagnostics;

namespace my_kiosk
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            lb_price1.Text = 185_000.ToString("N0");
            lb_price2.Text = 465_000.ToString("N0");
            lb_price3.Text = 224_000.ToString("N0");
            lb_price4.Text = 264_000.ToString("N0");
            lb_price5.Text = 223_000.ToString("N0");
        }

        char category = '\0';
        int price1 = 185_000, price2 = 465_000, price3 = 224_000, price4 = 264_000, price5 = 223_000;
        int totalPrice = 0;
        string strOrder = "";
        int needPower;               //gpu가 요구하는 전력크기
        bool assembleClick = false;  //조립여부 확인하는 변수
        string path = Application.StartupPath;  // 이미지 파일 주소 오류 방지
        private void btn_showCPU_Click(object sender, EventArgs e)
        {
            category = 'c';
            pictureBox1.Image = Image.FromFile(path + "computer_cpu.png");
            pictureBox2.Image = Image.FromFile(path + "computer_cpu.png");
            pictureBox3.Image = Image.FromFile(path + "computer_cpu.png");
            pictureBox4.Image = Image.FromFile(path + "computer_cpu.png");
            pictureBox5.Image = Image.FromFile(path + "computer_cpu.png");

            lb_productName1.Text = "[AMD] 라이젠5 버미어 5600";
            lb_productName2.Text = "[AMD] 라이젠7 라파엘 7800X3D";
            lb_productName3.Text = "[AMD] 라이젠5 세잔 5600GT";
            lb_productName4.Text = "[INTEL] 인텔 코어 Ultra 5 프로세서 225 (애로우레이크)";
            lb_productName5.Text = "[INTEL] 코어 i5-14400F";
            textBox1.Text = "CPU코어 수 : 6     CMOS : TSMC 7nm FinFET\r\n스레드 수 : 12      기본클럭 : 3.5GHz\r\nTDP : 65W           최대온도 : 90℃ \r\n";
            textBox2.Text = "CPU코어 수 : 8    CMOS : TSMC 5nm FinFET\r\n스레드 수 : 16     기본클럭 : 4.2GHz\r\nTDP : 120W        최대온도 : 89℃\r\n";
            textBox3.Text = "CPU코어 수 : 6     CMOS : TSMC 7nm FinFET\r\n스레드 수 : 12      기본클럭 : 3.6GHz\r\nTDP : 65W           최대온도 : 95℃ \r\n";
            textBox4.Text = "CPU코어 수 : 10   기본클럭 : 3.3GHz\r\n스레드 수 : 10      PBP : 65W\r\n";
            textBox5.Text = "CPU코어 수 : 10    프로세서 기반 성능 : 65W\r\n스레드 수 : 16       최대 터보 성능 : 148W\r\n기본클럭 : 2.5GHz  최대클럭 : 4.7GHz\r\n";

            price1 = 185_000; price2 = 465_000; price3 = 224_000; price4 = 264_000; price5 = 223_000;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showGPU_Click(object sender, EventArgs e)
        {
            category = 'g';
            pictureBox1.Image = Image.FromFile(path + "computer_graphic_card.png");
            pictureBox2.Image = Image.FromFile(path + "computer_graphic_card.png");
            pictureBox3.Image = Image.FromFile(path + "computer_graphic_card.png");
            pictureBox4.Image = Image.FromFile(path + "computer_graphic_card.png");
            pictureBox5.Image = Image.FromFile(path + "computer_graphic_card.png");

            lb_productName1.Text = "[MSI] 지포스 RTX 5060 벤투스 2X OC D7 8GB";
            lb_productName2.Text = "[MSI] 지포스 RTX 5060 Ti 벤투스 2X OC 플러스 D7 8GB";
            lb_productName3.Text = "[MSI] 지포스 RTX 3050 벤투스 2X E OC D6 6GB";
            lb_productName4.Text = "[ASUS] PRIME 라데온 RX 9070 XT OC D6 16GB";
            lb_productName5.Text = "[ASRock] 라데온 RX 9060 Challenger D6 8GB";
            textBox1.Text = "CUDA코어 : 3840개    메모리 속도 : 28GHz\r\n메모리 : 8GB GDDR7   메모리 버스 : 128-bit\r\n전력 소비 : 145W       권장 파워서플라이 : 550W\r\n";
            textBox2.Text = "CUDA코어 : 4608개    메모리 속도 : 28GHz\r\n메모리 : 16GB GDDR7 메모리 버스 : 128-bit\r\n전력 소비 : 180W       권장 파워서플라이 : 600W\r\n";
            textBox3.Text = "코어 : 2304개            메모리 속도 : 14GHz\r\n메모리 : 6GB GDDR6   메모리 버스 : 128-bit\r\n전력 소비 : 70W         권장 파워서플라이 : 300W\r\n";
            textBox4.Text = "스트림 프로세서 : 4096개   메모리 속도 : 20GHz\r\n메모리 : 16GB GDDR6        메모리 버스 : 256-bit\r\n권장 파워서플라이 : 750W\r\n";
            textBox5.Text = "스트림 프로세서 : 1792개   메모리 속도 : 18GHz\r\n메모리 : 8GB GDDR6          메모리 버스 : 128-bit\r\n권장 파워서플라이 : 500W\r\n";

            price1 = 609_000; price2 = 679_000; price3 = 342_000; price4 = 1_179_990; price5 = 469_000;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showRAM_Click(object sender, EventArgs e)
        {
            category = 'r';
            pictureBox1.Image = Image.FromFile(path + "computer_memory.png");
            pictureBox2.Image = Image.FromFile(path + "computer_memory.png");
            pictureBox3.Image = Image.FromFile(path + "computer_memory.png");
            pictureBox4.Image = Image.FromFile(path + "computer_memory.png");
            pictureBox5.Image = Image.FromFile(path + "computer_memory.png");

            lb_productName1.Text = "[삼성전자] 삼성 DDR4 PC4-25600";
            lb_productName2.Text = "[삼성전자] 삼성 DDR5 PC5-44800";
            lb_productName3.Text = "[에센코어] 에센코어 KLEVV DDR5 PC5-44800 CL46";
            lb_productName4.Text = "[Team Group] 팀그룹 DDR4 PC4-25600 Elite 서린";
            lb_productName5.Text = "[SK hynix] SK하이닉스 DDR5 PC5-44800";
            textBox1.Text = "용량 : 8GB";
            textBox2.Text = "용량 : 8GB";
            textBox3.Text = "용량 : 16GB";
            textBox4.Text = "용량 : 8GB";
            textBox5.Text = "용량 : 16GB";

            price1 = 131_000; price2 = 182_000; price3 = 338_930; price4 = 106_000; price5 = 342_500;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showPower_Click(object sender, EventArgs e)
        {
            category = 'p';
            pictureBox1.Image = Image.FromFile(path + "computer_dengen_unit.png");
            pictureBox2.Image = Image.FromFile(path + "computer_dengen_unit.png");
            pictureBox3.Image = Image.FromFile(path + "computer_dengen_unit.png");
            pictureBox4.Image = Image.FromFile(path + "computer_dengen_unit.png");
            pictureBox5.Image = Image.FromFile(path + "computer_dengen_unit.png");

            lb_productName1.Text = "[마이크로닉스] Classic II 80PLUS GOLD 풀모듈러 ATX3.1";
            lb_productName2.Text = "[MSI] MAG A500N-H (ATX/500W) [블랙]";
            lb_productName3.Text = "[ABKO] 코어맥스 CM-700B ETA BRONZE ATX [블랙]";
            lb_productName4.Text = "[마이크로닉스] Classic II 풀체인지 ATX3.1 [블랙]";
            lb_productName5.Text = "[MSI] MAG A750BN III 80PLUS BRONZE ATX 3.1 [블랙]";
            textBox1.Text = "정격출력 : 850W   80PLUS : 230V EU Gold\r\n팬 : 120mm FDB fan\r\n";
            textBox2.Text = "정격출력 : 500W\r\n팬 : 120mm Hydraulic Fan\r\n";
            textBox3.Text = "정격출력 : 700W   80PLUS : 230V Bronze\r\n소음 : 25~40dB\r\n";
            textBox4.Text = "정격출력 : 700W   80PLUS BRONZE\r\nPCIE5.1";
            textBox5.Text = "";

            price1 = 139_000; price2 = 37_000; price3 = 46_900; price4 = 83_900; price5 = 83_330;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showMainBoard_Click(object sender, EventArgs e)
        {
            category = 'm';
            pictureBox1.Image = Image.FromFile(path + "computer_motherboard.png");
            pictureBox2.Image = Image.FromFile(path + "computer_motherboard.png");
            pictureBox3.Image = Image.FromFile(path + "computer_motherboard.png");
            pictureBox4.Image = Image.FromFile(path + "computer_motherboard.png");
            pictureBox5.Image = Image.FromFile(path + "computer_motherboard.png");

            lb_productName1.Text = "[ASUS] PRIME A520M-K 대원CTS (AMD A520/M-ATX)";
            lb_productName2.Text = "[MSI] PRO H610M-E DDR4 (인텔H610/M-ATX)";
            lb_productName3.Text = "[MSI] PRO B650M-P (AMD B650/M-ATX)";
            lb_productName4.Text = "[MSI] PRO B850M-P (AMD B850/M-ATX)";
            lb_productName5.Text = "[ASRock] A520M-HDV 에즈윈 (AMD A520/M-ATX)";
            textBox1.Text = "메모리 : DDR4 2개";
            textBox2.Text = "메모리 : DDR4 2개";
            textBox3.Text = "메모리 : DDR5 4개";
            textBox4.Text = "메모리 : DDR5 4개";
            textBox5.Text = "메모리 : DDR4 2개";

            price1 = 69_000; price2 = 85_500; price3 = 122_990; price4 = 189_000; price5 = 73_000;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showCase_Click(object sender, EventArgs e)
        {
            category = 'k';
            pictureBox1.Image = Image.FromFile(path + "computer_case.png");
            pictureBox2.Image = Image.FromFile(path + "computer_case.png");
            pictureBox3.Image = Image.FromFile(path + "computer_case.png");
            pictureBox4.Image = Image.FromFile(path + "computer_case.png");
            pictureBox5.Image = Image.FromFile(path + "computer_case.png");

            lb_productName1.Text = "[DAVEN] 라피네";
            lb_productName2.Text = "[ABKO] U30 마린 [블랙]";
            lb_productName3.Text = "[DAVEN] D6 MESH 강화유리 [블랙]";
            lb_productName4.Text = "[ABKO] O20M 오피스 [블랙]";
            lb_productName5.Text = "[아마퀘스트] K230B (랙마운트/2U)";
            textBox1.Text = "분류 : 미니타워\r\n크기 : 181 x 308 x 352 mm\r\n";
            textBox2.Text = "분류 : 미들타워\r\n크기 : 212 x 420 x 485 mm\r\n2면 강화유리\r\n";
            textBox3.Text = "분류 : 미들타워\r\n크기 : 216 x 463 x 366 mm\r\n2면 강화유리\r\n";
            textBox4.Text = "분류 : 미니타워\r\n크기 :  165 x 280 x 350 mm \r\n";
            textBox5.Text = "분류 : 허브 랙용 서버 케이스\r\n크기 : 430 x 300 x 88 mm\r\n";

            price1 = 15_500; price2 = 39_900; price3 = 40_640; price4 = 21_400; price5 = 59_990;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }

        private void btn_showStorage_Click(object sender, EventArgs e)
        {
            category = 's';
            pictureBox1.Image = Image.FromFile(path + "computer_ssd.png");
            pictureBox2.Image = Image.FromFile(path + "computer_ssd.png");
            pictureBox3.Image = Image.FromFile(path + "computer_ssd.png");
            pictureBox4.Image = Image.FromFile(path + "computer_harddisk.png");
            pictureBox5.Image = Image.FromFile(path + "computer_harddisk.png");

            lb_productName1.Text = "[TWSC] CUSU CV3500Q M.2 NVMe 2280";
            lb_productName2.Text = "[에센코어] KLEVV CRAS C910 M.2 NVMe 2280";
            lb_productName3.Text = "[삼성전자] 공식인증 870 EVO SATA";
            lb_productName4.Text = "[Western Digital] BLUE HDD 2TB WD20EZBX";
            lb_productName5.Text = "[SEAGATE] BARRACUDA HDD 1TB ST1000DM014 패키지";
            textBox1.Text = "용량 : 512GB\r\n폼팩터 : M.2 2280 폼팩터\r\nMTBF : 1,500,000hours\r\n";
            textBox2.Text = "용량 : 500GB\r\n폼팩터 : M.2 2280\r\nTBW : 2800\r\n";
            textBox3.Text = "용량 : 500GB\r\n인터페이스 : SATA 6GB/s\r\nMTBF : 1,500,000hours\r\n";
            textBox4.Text = "";
            textBox5.Text = "";

            price1 = 128_000; price2 = 167_000; price3 = 202_000; price4 = 145_000; price5 = 149_000;
            lb_price1.Text = price1.ToString("N0");
            lb_price2.Text = price2.ToString("N0");
            lb_price3.Text = price3.ToString("N0");
            lb_price4.Text = price4.ToString("N0");
            lb_price5.Text = price5.ToString("N0");

            numericUpDown_num1.Value = 0; numericUpDown_num2.Value = 0; numericUpDown_num3.Value = 0; numericUpDown_num4.Value = 0; numericUpDown_num5.Value = 0;
        }




        private void btn_basker1_Click(object sender, EventArgs e)
        {
            totalPrice += price1 * (int)numericUpDown_num1.Value;
            lb_totalPrice.Text = totalPrice.ToString("N0");
            tb_basket.Text = "";
            strOrder += lb_productName1.Text + "\t" + numericUpDown_num1.Value + "개 \r\n";
            tb_basket.Text = strOrder;

            numericUpDown_num1.Value = 0;
        }

        private void btn_basker2_Click(object sender, EventArgs e)
        {
            totalPrice += price2 * (int)numericUpDown_num2.Value;
            lb_totalPrice.Text = totalPrice.ToString("N0");
            tb_basket.Text = "";
            strOrder += lb_productName2.Text + "\t" + numericUpDown_num2.Value + "개 \r\n";
            tb_basket.Text = strOrder;

            numericUpDown_num2.Value = 0;
        }

        private void btn_basker3_Click(object sender, EventArgs e)
        {
            totalPrice += price3 * (int)numericUpDown_num3.Value;
            lb_totalPrice.Text = totalPrice.ToString("N0");
            tb_basket.Text = "";
            strOrder += lb_productName3.Text + "\t" + numericUpDown_num3.Value + "개 \r\n";
            tb_basket.Text = strOrder;

            numericUpDown_num3.Value = 0;
        }

        private void btn_basker4_Click(object sender, EventArgs e)
        {
            totalPrice += price4 * (int)numericUpDown_num4.Value;
            lb_totalPrice.Text = totalPrice.ToString("N0");
            tb_basket.Text = "";
            strOrder += lb_productName4.Text + "\t" + numericUpDown_num4.Value + "개 \r\n";
            tb_basket.Text = strOrder;

            numericUpDown_num4.Value = 0;
        }

        private void btn_basker5_Click(object sender, EventArgs e)
        {
            totalPrice += price5 * (int)numericUpDown_num5.Value;
            lb_totalPrice.Text = totalPrice.ToString("N0");
            tb_basket.Text = "";
            strOrder += lb_productName5.Text + "\t" + numericUpDown_num5.Value + "개 \r\n";
            tb_basket.Text = strOrder;

            numericUpDown_num5.Value = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (radioAssemble.Checked == true)
            {
                MessageBox.Show("조립을 선택하셨습니다.");
            }
            else if (radioNoAssemble.Checked == true)
            {
                MessageBox.Show("비조립을 선택하셨습니다.");
            }
            else
            {
                MessageBox.Show("조립 또는 비조립을 선택해주세요.");
            }

            if (radioAssemble.Checked == true || radioNoAssemble.Checked == true)
            {
                Payment payment = new Payment(totalPrice, strOrder);
                payment.Show();
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            totalPrice = 0;
            lb_totalPrice.Text = "-";
            strOrder = "";
            tb_basket.Text = "";
        }
    }
}
