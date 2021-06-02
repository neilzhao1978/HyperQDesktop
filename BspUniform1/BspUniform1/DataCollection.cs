using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;


namespace BspUniform1
{
    public partial class DataCollection: Form
    {

        BluetoothLECode bluetooth;
        string BluetoothLE = "";


        public static string GATT_SERVICE_PRIMARY = "00001000-0000-1000-8000-00805f9b34fb";
        public static string CHARACTERISTIC_WRITEABLE = "00001001-0000-1000-8000-00805f9b34fb";
        public static string CHARACTERISTIC_READABLE = "00001002-0000-1000-8000-00805f9b34fb";

        public static string GATT_SERVICE_PRIMARYNEW1 = "0000ffb0-0000-1000-8000-00805f9b34fb";
        public static string CHARACTERISTIC_WRITEABLENEW1 = "0000ffb1-0000-1000-8000-00805f9b34fb";
        public static string CHARACTERISTIC_READABLENEW1 = "0000ffb2-0000-1000-8000-00805f9b34fb";

        bool isConnected;
        private Button button1;
        private TextBox textBox1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;

        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        public DataCollection()
        {
            InitializeComponent();
            BluetoothLE = System.Configuration.ConfigurationManager.AppSettings["BluetoothLE"];
            string _serviceGuid = GATT_SERVICE_PRIMARY;//蓝牙服务的uuid;
            string _writeCharacteristicGuid = CHARACTERISTIC_WRITEABLE;//蓝牙写的uuid;
            string _notifyCharacteristicGuid = CHARACTERISTIC_READABLE;//蓝牙读的uuid;




            bluetooth = new BluetoothLECode(_serviceGuid, _writeCharacteristicGuid, _notifyCharacteristicGuid);
            bluetooth.ValueChanged += Bluetooth_ValueChanged;


        }
        private void Bluetooth_ValueChanged(MsgType type, string str, byte[] data)
        {
            Program.allMsg.Append(Environment.NewLine).Append(str);

            
            //Console.WriteLine(str);
        }

        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(462, 237);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(141, 48);
            this.button1.TabIndex = 0;
            this.button1.Text = "recover";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(12, 12);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBox1.Size = new System.Drawing.Size(444, 263);
            this.textBox1.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(462, 178);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(59, 53);
            this.button2.TabIndex = 2;
            this.button2.Text = "refresh";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(462, 120);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(141, 52);
            this.button3.TabIndex = 3;
            this.button3.Text = "write";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(462, 58);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(141, 44);
            this.button4.TabIndex = 4;
            this.button4.Text = "selectDevice";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(527, 179);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(76, 52);
            this.button5.TabIndex = 5;
            this.button5.Text = "clear";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // DataCollection
            // 
            this.ClientSize = new System.Drawing.Size(663, 287);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Name = "DataCollection";
            this.Load += new System.EventHandler(this.DataCollection_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private async void OnBLEAdded()
        {
            await bluetooth.SelectDeviceFromIdAsync("e7:07:b6:00:e8:01");//蓝牙设备MAC地址
        }

        private void DataCollection_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //bluetooth.CurrentDeviceMAC = "e7:07:b6:00:e8:01";
            bluetooth.StartBleDeviceWatcher();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.textBox1.Text = Program.allMsg.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {

            byte[] dataBytes = new byte[10];
            // 5A 0A 01 15 03 17 11 06 08 B5
            dataBytes[0] = 0x5A;
            dataBytes[1] = 0x0A;
            dataBytes[2] = 0x01;
            dataBytes[3] = 0x15;
            dataBytes[4] = 0x03;
            dataBytes[5] = 0x17;
            dataBytes[6] = 0x11;
            dataBytes[7] = 0x06;
            dataBytes[8] = 0x08;
            dataBytes[9] = 0xB5;
            bluetooth.Write(dataBytes);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            bluetooth.SelectDeviceFromIdAsync("e7:07:b6:00:e8:01");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Program.allMsg.Clear();
            this.textBox1.Text = Program.allMsg.ToString();
        }
    }
}

