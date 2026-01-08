using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.IO.Ports;
using System.Collections;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using System.Security.Cryptography;
using System.Management;

namespace IAP_Demo
{
    public partial class IAP_Programmer : Form
    {
        public class FILEPARTINFO
        {
            public uint PartStartAddress;
            public uint PartEndAddress;
            public uint PartSize;
            public uint PartChecksum;
            public byte[] PartData;
        }

        public enum HardwareEnum
        {
            // 硬件
            Win32_Processor, // CPU 处理器
            Win32_PhysicalMemory, // 物理内存条
            Win32_Keyboard, // 键盘
            Win32_PointingDevice, // 点输入设备，包括鼠标。
            Win32_FloppyDrive, // 软盘驱动器
            Win32_DiskDrive, // 硬盘驱动器
            Win32_CDROMDrive, // 光盘驱动器
            Win32_BaseBoard, // 主板
            Win32_BIOS, // BIOS 芯片
            Win32_ParallelPort, // 并口
            Win32_SerialPort, // 串口
            Win32_SerialPortConfiguration, // 串口配置
            Win32_SoundDevice, // 多媒体设置，一般指声卡。
            Win32_SystemSlot, // 主板插槽 (ISA & PCI & AGP)
            Win32_USBController, // USB 控制器
            Win32_NetworkAdapter, // 网络适配器
            Win32_NetworkAdapterConfiguration, // 网络适配器设置
            Win32_Printer, // 打印机
            Win32_PrinterConfiguration, // 打印机设置
            Win32_PrintJob, // 打印机任务
            Win32_TCPIPPrinterPort, // 打印机端口
            Win32_POTSModem, // MODEM
            Win32_POTSModemToSerialPort, // MODEM 端口
            Win32_DesktopMonitor, // 显示器
            Win32_DisplayConfiguration, // 显卡
            Win32_DisplayControllerConfiguration, // 显卡设置
            Win32_VideoController, // 显卡细节。
            Win32_VideoSettings, // 显卡支持的显示模式。

            // 操作系统
            Win32_TimeZone, // 时区
            Win32_SystemDriver, // 驱动程序
            Win32_DiskPartition, // 磁盘分区
            Win32_LogicalDisk, // 逻辑磁盘
            Win32_LogicalDiskToPartition, // 逻辑磁盘所在分区及始末位置。
            Win32_LogicalMemoryConfiguration, // 逻辑内存配置
            Win32_PageFile, // 系统页文件信息
            Win32_PageFileSetting, // 页文件设置
            Win32_BootConfiguration, // 系统启动配置
            Win32_ComputerSystem, // 计算机信息简要
            Win32_OperatingSystem, // 操作系统信息
            Win32_StartupCommand, // 系统自动启动程序
            Win32_Service, // 系统安装的服务
            Win32_Group, // 系统管理组
            Win32_GroupUser, // 系统组帐号
            Win32_UserAccount, // 用户帐号
            Win32_Process, // 系统进程
            Win32_Thread, // 系统线程
            Win32_Share, // 共享
            Win32_NetworkClient, // 已安装的网络客户端
            Win32_NetworkProtocol, // 已安装的网络协议
            Win32_PnPEntity,//all device
        }

        public static string[] MulGetHardwareInfo(HardwareEnum hardType, string propKey)
        {

            List<string> deviceList = new List<string>();
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("select * from " + hardType))
                {
                    var hardInfos = searcher.Get();
                    foreach (var hardInfo in hardInfos)
                    {
                        deviceList.Add(hardInfo.Properties[propKey].Value.ToString());
                    }

                    searcher.Dispose();
                }
                return deviceList.ToArray();
            }
            catch
            {
                return null;
            }
            finally
            { deviceList = null; }
        }

        SerialPort sp = new SerialPort();

        delegate void dShowForm();
        ProgressBarForm frm_Progress = new ProgressBarForm();

        public static object lockIniDevice= new object();
        public bool m_InitFlag = false;

        public int m_PortNameSelectUART = 0;

        Thread newth = null;

        void ShowForm()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new dShowForm(this.ShowForm));
            }
            else
            {
                frm_Progress.ShowDialog(this);
            }
        }
        public IAP_Programmer()
        {
            InitializeComponent();
#if false
            if (File.Exists(ShareParameter.ConfigFilePath))
            {
                XmlDocument xmlDoc = OperateXML.LoadXMLFile(ShareParameter.ConfigFilePath);
                XmlElement root = xmlDoc.DocumentElement;
                OperateXML.LoadValue(xmlDoc);
                LoadSettrings();
            }
            else
            {
                XmlDocument xmlDoc = OperateXML.CreateXMLFile();
                XmlElement root = xmlDoc.DocumentElement;
                OperateXML.AddInfo(xmlDoc);
                OperateXML.SaveXMLDoc(xmlDoc, ShareParameter.ConfigFilePath);
                OperateXML.LoadValue(xmlDoc);
                LoadSettrings();
            }

  #else          
            comboBoxBaudRate.SelectedIndex = 11;
#endif
            m_InitFlag = true;
            Control.CheckForIllegalCrossThreadCalls = false;
            newth = new System.Threading.Thread(new System.Threading.ThreadStart(InitDeviceThread));
            newth.CurrentCulture = Thread.CurrentThread.CurrentCulture;
            newth.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            newth.Start();
        }

        private string BinAddr="";

        private void LoadSettrings()
        {
            int index = 0;

            //PortName
            try
            {
                index = int.Parse(ShareParameter.COMPort);
            }
            catch
            {
                index = -1;
            }

            m_PortNameSelectUART = index;
            //boud rate
            for (index = 0; index < comboBoxBaudRate.Items.Count; index++)
            {
                if (comboBoxBaudRate.Items[index].ToString() == ShareParameter.BoudRate)
                {
                    comboBoxBaudRate.SelectedIndex = index;
                    break;
                }
            }
            if(index == comboBoxBaudRate.Items.Count)
            {
                comboBoxBaudRate.Text = ShareParameter.BoudRate;
            }


            //APP
            BinAddr = ShareParameter.BinAddress;
            textBoxFilePath.Text = ShareParameter.File;
        }

        private void SetShareParameter()
        {
            if (File.Exists(ShareParameter.ConfigFilePath))
            {
                XmlDocument xmlDoc = OperateXML.LoadXMLFile(ShareParameter.ConfigFilePath);
                OperateXML.SetXMLNodeInnerText(xmlDoc, @"Configuration/COMPort", comboBoxPortName.SelectedIndex.ToString());
                OperateXML.SetXMLNodeInnerText(xmlDoc, @"Configuration/BoudRate", comboBoxBaudRate.Text);
                OperateXML.SetXMLNodeInnerText(xmlDoc, @"Configuration/BinAddress", textBox_StartAddress.Text);
                OperateXML.SetXMLNodeInnerText(xmlDoc, @"Configuration/File", textBoxFilePath.Text);

                OperateXML.SaveXMLDoc(xmlDoc, ShareParameter.ConfigFilePath);
            }
        }

        private void InitDeviceThread()
        {
            while(m_InitFlag)
            {
                InitDevice();
                Thread.Sleep(1000);
            }
        }

        private bool GetFileInfo(out uint StartAddr, out uint datalength, out uint crc, out List<FILEPARTINFO>  FIleInfo, string filePath)
        {
            StartAddr = 0;
            datalength = 0;
            crc = 0;
            FIleInfo = null;
            if (filePath == string.Empty)
                return false;
            string temp3 = filePath.Substring(filePath.LastIndexOf(@"\"));
            string tempType = temp3.ToUpper();

            if (tempType.Substring(tempType.Length - 3, 3) == "HEX")
            {
                FIleInfo = AddValueHex(filePath, out datalength, out crc);
                StartAddr = 0;
            }
            else if (tempType.Substring(tempType.Length - 3, 3) == "BIN")
            {
                FIleInfo = AddValueBin(filePath, out datalength, out crc);
                string strAddr = textBox_StartAddress.Text;
                StartAddr = StringToUInt32(strAddr, 16);
            }
            else
            {
                MessageBox.Show("The file format error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                       MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                frm_Progress.CloseBar();
                return false; 
            }

            if (FIleInfo == null)
            {
                MessageBox.Show("The file format error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                       MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                frm_Progress.CloseBar();
                return false; 
            }
            if (FIleInfo.Count == 0)
            {
                MessageBox.Show("The file format error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                       MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                frm_Progress.CloseBar();
                return false;
            }
            return true;
        }

        private uint GetLoadFileCRCCode(byte[] pFileAllData, int reallength, UInt32 crc)
        {
            int kk = reallength;

            int i;

            for (i = 0; i < kk; i++)
            {
                byte ch = pFileAllData[i];
                for (int j = 0; j < 8; j++)
                {
                    UInt32 b = (ch ^ crc) & 1;
                    crc >>= 1;
                    if (b>0) crc = crc ^ 0xEDB88320;
                    ch >>= 1;
                }
            }
            return crc;
        }

        private void DownloadThreadRS232()
        {
            lock (lockIniDevice)
            {
                List<FILEPARTINFO> FIleInfo = null;

                new System.Threading.Thread(new System.Threading.ThreadStart(ShowForm)).Start();
                frm_Progress.SetOprationInfo("Downloading.......");
                frm_Progress.SetProgress(100, 0);

                uint StartAddr = 0;
                uint datalength = 0;
                uint data_crc = 0;
                if (!GetFileInfo(out StartAddr, out datalength, out data_crc, out FIleInfo, textBoxFilePath.Text))
                {
                    frm_Progress.CloseBar();
                    sp.Close();
                    return;
                }

                textBox_DataLength.Text = datalength.ToString() + " Bytes";
                textBox_Crc.Text = "0x"+data_crc.ToString("X8");

                byte[] sendbuff = new byte[2];
                byte[] recvbuff = new byte[2];

                //send 5AA5
                sendbuff[0] = 0x5A;
                sendbuff[1] = 0xA5;
                recvbuff[0] = 0x00;
                recvbuff[1] = 0x00;
                if (!PortCommunicationRS232Special(sendbuff, recvbuff))
                {
                    MessageBox.Show("Serial port communication error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    frm_Progress.CloseBar();
                    sp.Close();
                    return;
                }
                else
                {
                    if ((recvbuff[0] != 0xCC) || (recvbuff[1] != 0xDD))
                    {
                        MessageBox.Show("Download error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        frm_Progress.CloseBar();
                        sp.Close();
                        return;
                    }
                }
                frm_Progress.SetProgress(100, 5);
                Thread.Sleep(800);
                //send 5A01
                sendbuff[0] = 0x5A;
                sendbuff[1] = 0x01;
                recvbuff[0] = 0x00;
                recvbuff[1] = 0x00;
                if (!PortCommunicationRS232(sendbuff, recvbuff))
                {
                    MessageBox.Show("Serial port communication error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    frm_Progress.CloseBar();
                    sp.Close();
                    return;
                }
                else
                {
                    if ((recvbuff[0] != 0xCC) || (recvbuff[1] != 0xDD))
                    {
                        MessageBox.Show("Download error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        frm_Progress.CloseBar();
                        sp.Close();
                        return;
                    }
                }
                frm_Progress.SetProgress(100, 10);
                //send file data
                string strSend = string.Empty;
                byte[] DataSendBuff = new byte[2054];
                uint checksum = 0;
                for (int i = 0; i < FIleInfo.Count; i++)
                {
                    DataSendBuff[0] = 0x31;
                    checksum = 0;
                    uint address = StartAddr + FIleInfo[i].PartStartAddress;
                    DataSendBuff[1] = (byte)(address >> 24);
                    checksum += DataSendBuff[1];
                    DataSendBuff[2] = (byte)((address >> 16) & 0x00FF);
                    checksum += DataSendBuff[2];
                    DataSendBuff[3] = (byte)((address >> 8) & 0x0000FF);
                    checksum += DataSendBuff[3];
                    DataSendBuff[4] = (byte)((address >> 0) & 0x000000FF);
                    checksum += DataSendBuff[4];

                    for (int k = 0; k < 2048; k++)
                    {
                        DataSendBuff[5 + k] = FIleInfo[i].PartData[k];
                        checksum += DataSendBuff[5 + k];
                    }

                    DataSendBuff[2053] = (byte)checksum;

                    recvbuff[0] = 0x00;
                    recvbuff[1] = 0x00;
                    if (!PortCommunicationRS232(DataSendBuff, recvbuff))
                    {
                        MessageBox.Show("Serial port communication error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        frm_Progress.CloseBar();
                        sp.Close();
                        return;
                    }
                    else
                    {
                        if ((recvbuff[0] != 0xCC) || (recvbuff[1] != 0xDD))
                        {
                            MessageBox.Show("Download error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                            frm_Progress.CloseBar();
                            sp.Close();
                            return;
                        }
                    }
                    int kkk = 10 + (i + 1) * 80 / FIleInfo.Count;
                    frm_Progress.SetProgress(100, kkk);
                }

                //send 5A02
                sendbuff[0] = 0x5A;
                sendbuff[1] = 0x02;
                recvbuff[0] = 0x00;
                recvbuff[1] = 0x00;
                if (!PortCommunicationRS232(sendbuff, recvbuff))
                {
                    MessageBox.Show("Serial port communication error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                    frm_Progress.CloseBar();
                    sp.Close();
                    return;
                }
                else
                {
                    if ((recvbuff[0] != 0xCC) || (recvbuff[1] != 0xDD))
                    {
                        MessageBox.Show("Download error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);
                        frm_Progress.CloseBar();
                        sp.Close();
                        return;
                    }
                }

                frm_Progress.SetProgress(100, 100);
                MessageBox.Show("Download succeed!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information,
                                                           MessageBoxDefaultButton.Button1, MessageBoxOptions.ServiceNotification);

                sp.Close();
            }
        }

        private long GetCurrentTimeSeconds()
        {
            long currentTicks = System.DateTime.Now.Ticks;
            System.DateTime dtFrom = new System.DateTime(1970, 1, 1, 0, 0, 0, 0);
            long currentMillis = (currentTicks - dtFrom.Ticks) / 1000/1000/10;
            return currentMillis;
        }

        private bool PortCommunicationRS232(byte [] sendBuff, byte [] recvBuff)
        {
            if (!sp.IsOpen)
                return false;

            if ((sendBuff == null) || (recvBuff == null))
                return false;

             try
            {
                sp.DiscardInBuffer();
            }
            catch
            {
                ;
            }


            try
            {
                sp.Write(sendBuff, 0, sendBuff.Length);
            }
            catch
            {
                return false;
            }

            int count = 0;
            int timeout = 0;
            while (true)
            {
                try
                {
                    recvBuff[count] = (byte)sp.ReadByte();
                    count++;
                    if (count >= recvBuff.Length)
                        break;
                }
                catch
                {
                    timeout++;
                    if (timeout >= 5)
                        return  false;
                    else
                        continue;
                }
            }

            return true;
        }

        private bool PortCommunicationRS232Special(byte[] sendBuff, byte[] recvBuff)
        {
            if (!sp.IsOpen)
                return false;

            if ((sendBuff == null) || (recvBuff == null))
                return false;

            if (recvBuff.Length < 2)
                return false;

            try
            {
                sp.DiscardInBuffer();
            }
            catch
            {
                ;
            }


            try
            {
                sp.Write(sendBuff, 0, sendBuff.Length);
            }
            catch
            {
                return false;
            }

            int timeout = 0;
            byte recvByte = 0;
            recvBuff[1] = 0x00;
            recvBuff[0] = 0x00;

            long  beginTimes = GetCurrentTimeSeconds();
            while (true)
            {
                try
                {
                    recvByte = (byte)sp.ReadByte();
                    if (recvByte == 0xCC)
                        recvBuff[0] = recvByte;
                    else if (recvByte == 0xDD)
                    {
                        recvBuff[1] = recvByte;
                    }
                    else
                    {
                        recvBuff[1] = 0x00;
                        recvBuff[0] = 0x00;
                    }

                    if ((recvBuff[0] == 0xCC) && (recvBuff[1] == 0xDD))
                        break;

                    long currentTimes = GetCurrentTimeSeconds();
                    if (currentTimes > beginTimes + 20)
                        break;
                }
                catch
                {
                    timeout++;
                    if (timeout >= 5)
                        return false;
                    else
                        continue;
                }
            }

            return true;
        }

        string[] dev;

        private void InitRS232PortName()
        {
            string[] str = MulGetHardwareInfo(HardwareEnum.Win32_SerialPort, "Name");
            if (str.Length == 0)
            {
                comboBoxPortName.Items.Clear();
            }
            else if (dev == null || (str.Length != dev.Length))
            {
            comboBoxPortName.Items.Clear();
                dev = str;
            }
            else if(comboBoxPortName.Items.Count > 0 )
            {
                int i = 0;
                for (i = 0; i < str.Length; i++)
                {
                    string s, s1;
                    s = str[i];
                    s1 = dev[i];
                    if (s != s1)
                    {
                        comboBoxPortName.Items.Clear();
                        break;
                    }
                }
                if (i >= str.Length)
                    return;
            }

            
          //  string[] str;// = SerialPort.GetPortNames();
            if (str.Length == 0)
            {
                //MessageBox.Show("No SerialPort！", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                foreach (string s in str)
                {
                    comboBoxPortName.Items.Add(s);
                }
            }
            if (m_PortNameSelectUART < comboBoxPortName.Items.Count)
                comboBoxPortName.SelectedIndex = m_PortNameSelectUART;
            else
                comboBoxPortName.SelectedIndex = -1;
        }

        private bool OpenSerialPort()
        {
            string s = comboBoxPortName.SelectedItem.ToString();
            if (string.IsNullOrEmpty(s))
            {
                MessageBox.Show("No USRT port", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            string a = "(COM";
            string b = ")";
            bool f = s.Contains(a);
            if (f)
            { 
                int indx = s.IndexOf(a);
                s = s.Remove(0, indx+1);
                f = s.Contains(b);
                if (f) 
                {
                    indx = s.IndexOf(b);
                    s = s.Substring(0, indx);
                }
            }

            try
            {
                sp.BaudRate = int.Parse(comboBoxBaudRate.Text);
                sp.PortName = s;
                sp.DataBits = 8;
                sp.Parity = Parity.None; 
                sp.StopBits = StopBits.One; 
                sp.ReadTimeout = 1*1000;
                sp.Open();
            }
            catch
            {
                return false;
            }

            if (sp.IsOpen)
            {
                return true;
            }
            return false;
        }

        private ArrayList SplitLength(string sourceString, int length)
        {
            ArrayList list = new ArrayList();
            for (int i = 0; i < sourceString.Trim().Length; i += length)
            {
                if (sourceString.Trim().Length - i >= length)
                {
                    list.Add(sourceString.Trim().Substring(i, length));
                }
                else
                {
                    list.Add(sourceString.Trim().Substring(i, sourceString.Trim().Length - i));
                }
            }
            return list;
        }

        public List<FILEPARTINFO> AddValueBin(string FilePath, out uint datalength, out uint crc)
        {
            datalength = 0;
            crc = 0;
            if (!File.Exists(FilePath))
            {
                return null;
            }

            List<FILEPARTINFO> partInfo;
            partInfo = new List<FILEPARTINFO>();

            FileStream fs = new FileStream(FilePath, FileMode.Open, FileAccess.Read);
            BinaryReader br = new BinaryReader(fs);
            uint fullLength = (uint)fs.Length, start_addr = 0;
            datalength = (uint) fs.Length;
            if (fullLength == 0)
                return null;
            while (fullLength>0)
            {
                uint partLength;
                if (fullLength > 0x800)
                    partLength = 0x800;
                else
                {
                    partLength = fullLength;
                }
            FILEPARTINFO tempInfo = new FILEPARTINFO();
                tempInfo.PartStartAddress = start_addr;
                tempInfo.PartEndAddress = start_addr + 0x800;
                start_addr = tempInfo.PartEndAddress;
                tempInfo.PartSize = 0x800;
                tempInfo.PartData = new byte[0x800];
                for (uint m = partLength; m < 0x800; m++)
                    tempInfo.PartData[m] = 0xFF;
            partInfo.Add(tempInfo);
 
                if(partInfo.Count > 0)
            {
                    for (int i = 0; i < partLength; i++)
                {
                        partInfo[partInfo.Count - 1].PartData[i] = br.ReadByte();
                    }
                    if (partLength > 0)
                        crc = GetLoadFileCRCCode(partInfo[partInfo.Count - 1].PartData, (int)partLength, crc);
                }
                fullLength -= partLength;
            }

            return partInfo;
        }

        public List<FILEPARTINFO> AddValueHex(string FilePath, out uint datalength, out uint crc)
        {
            datalength = 0;
            crc = 0;
            if (!File.Exists(FilePath))
            {
                return null;
            }

            List<FILEPARTINFO> partInfo;
            partInfo = new List<FILEPARTINFO>();

            ArrayList arr1 = new ArrayList();

            string[] readtxt = File.ReadAllLines(FilePath);
            string firstvalue = readtxt[0];
            uint offset = 0;
            uint segment_add = 0;
            uint partLength = 0;
            uint curLine_addr = 0xFFFFFFFF, last_addr = 0;

            for (uint line = 0; line < readtxt.Length; line++)
            {
                if(readtxt[line].Length == 0)
                    continue;
                if (readtxt[line].Substring(7, 2) == "04")
                {
                    uint q = Convert.ToUInt32(readtxt[line].Substring(9, 4), 16);//16进制转10进制，取04后面的数据0800，作为基地址
                    segment_add = Convert.ToUInt32(q * Math.Pow((double)2, (double)16));
               }
                else if ((readtxt[line].Substring(7, 2) == "01") || (line + 1 == readtxt.Length))
                {
                    break;
                }
                else if (readtxt[line].Substring(7, 2) != "00")
                {
                    continue;
                }
                else
                {
                    string[] str4 = Regex.Split(readtxt[line], ":");
                    string str5 = str4[1];
                    string strlength = str5.Substring(0, 2);
                    string str6 = str5.Substring(8, str5.Length - 2 - 8);
                    int ilength = int.Parse(strlength, System.Globalization.NumberStyles.HexNumber);
                    uint len = Convert.ToByte(strlength, 16);
                    datalength += len;
                    arr1 = SplitLength(str6, 2);
                    offset = Convert.ToUInt32(readtxt[line].Substring(3, 4), 16);//取当前行的地址

                    if(curLine_addr == 0xFFFFFFFF) //第一组数据，建立储存空间
                    {
                        last_addr = curLine_addr = segment_add + offset;
                        partLength = 0;
                    }
                    else
                        curLine_addr = segment_add + offset;
                    int jump = (int)(curLine_addr - last_addr);
                    if (jump >= 0x800 || jump < 0) {
 //                       Console.WriteLine("Address Jump pre:{0:X} now:{1:X}", last_addr, curLine_addr);
                            partLength = 0;
                            FILEPARTINFO tempInfo = new FILEPARTINFO();
                        tempInfo.PartStartAddress = last_addr = curLine_addr;
                        tempInfo.PartEndAddress = curLine_addr + 0x800;
                        tempInfo.PartSize = 0x800;
                        tempInfo.PartData = new byte[0x800];
                        for (int i = 0; i < 0x800; i++)
                            tempInfo.PartData[i] = 0xFF;
                        partInfo.Add(tempInfo);
                    }
                    if (arr1.Count != ilength)
                    {
                        MessageBox.Show("Error", "File error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

//					Console.WriteLine("put data {0:X}  len:{1}", curLine_addr , arr1.Count);
                        for (int i = 0; i < arr1.Count; i++)
                        {
                            byte[] ch = new byte[1];
					    if (partInfo.Count == 0 || partLength >= 0x800)
                            {
                                FILEPARTINFO tempInfo = new FILEPARTINFO();
					        tempInfo.PartStartAddress = curLine_addr;
					        tempInfo.PartEndAddress = curLine_addr + 0x800;
                                tempInfo.PartSize = 0x800;
                                tempInfo.PartData = new byte[0x800];
                                for (int mi = 0; mi < 0x800; mi++)
                                    tempInfo.PartData[mi] = 0xFF;
                                partInfo.Add(tempInfo);
//					        Console.WriteLine("3 data {0:X}-{1:X}, len:{2}", tempInfo.PartStartAddress, tempInfo.PartEndAddress, tempInfo.PartSize);
					        partLength = 0;
                        }

					    ch[0] = Convert.ToByte(arr1[i].ToString(), 16);
					    partInfo[partInfo.Count - 1].PartData[partLength] = ch[0];
					    partLength++;
                            crc = GetLoadFileCRCCode(ch, 1, crc);
                     }
					last_addr = curLine_addr + len;
                }
            }
            return partInfo;
        }

        private void InitDevice()
        {
            lock (lockIniDevice)
            {
//                label2.Text = "UART Port";
                comboBoxBaudRate.Enabled = true;
                label6.Enabled = true;
                InitRS232PortName();
            }
        }

        public static uint StringToUInt32(string value, int fromBase)
        {
            if (string.IsNullOrEmpty(value))
            {
                return 0;
            }
            else
            {
                try
                {
                    return Convert.ToUInt32(value, fromBase);
                }
                catch
                {
                    return 0;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
        }

        private void IAPDemo_FormClosing(object sender, FormClosingEventArgs e)
        {
            SetShareParameter();
            m_InitFlag = false;
            if (newth != null)
            {
                if (newth.IsAlive)
                {
                    newth.Abort();
                    newth = null;
                }
            }
        }

        private void comboBoxPortName_SelectedIndexChanged(object sender, EventArgs e)
        {
            m_PortNameSelectUART = comboBoxPortName.SelectedIndex;
        }

        private void textBox_hexdata_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = "0123456789ABCDEFabcdef\b".IndexOf(char.ToUpper(e.KeyChar)) < 0;
        }

        private void comboBoxBaudRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = "0123456789\b".IndexOf(char.ToUpper(e.KeyChar)) < 0;
        }

        private void textBoxFile1Path_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                    e.Effect = DragDropEffects.Link;
            }
            else
                e.Effect= DragDropEffects.None;
        }

        private void textBoxFile1Path_DragDrop(object sender, DragEventArgs e)
        {
            textBoxFilePath.Text = ((System.Array)e.Data.GetData(DataFormats.FileDrop)).GetValue(0).ToString();
        }



        private void textBoxFile1Path_TextChanged(object sender, EventArgs e)
        {
            List<FILEPARTINFO> FIleInfo = null;
            uint StartAddr = 0;
            uint datalength = 0;
            uint data_crc = 0;
            if (!GetFileInfo(out StartAddr, out datalength, out data_crc, out FIleInfo, textBoxFilePath.Text))
            {
                frm_Progress.CloseBar();
                sp.Close();
                return;
            }
            string temp3 = textBoxFilePath.Text;
            string tempType = temp3.ToUpper();

            if (tempType.Substring(tempType.Length - 3, 3) == "BIN")
            {
                if (BinAddr != "")
                    textBox_StartAddress.Text = BinAddr;
                else
                    textBox_StartAddress.Text = FIleInfo[0].PartStartAddress.ToString("X8");
            } 
            else
                textBox_StartAddress.Text = FIleInfo[0].PartStartAddress.ToString("X8");
            textBox_DataLength.Text = datalength.ToString() + " Bytes";
            textBox_Crc.Text = "0x" + data_crc.ToString("X8");
        }


        private void buttonOpenfile_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Supported Files(*.bin,*.hex)|*.bin;*.hex|Intel BIN Files(*.bin)|*.bin|Hes Files(*.hex)|*.hex|All FIles(*.*)|*.*";
            ofd.Title = "Open File";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string temp3 = ofd.FileName.Substring(ofd.FileName.LastIndexOf(@"\"));
                string tempType = temp3.ToUpper();
                temp3 = tempType.Substring(tempType.Length - 3, 3);
                if (temp3 != "HEX" && temp3 != "BIN")
                {
                    MessageBox.Show("The download file format error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error,
                                                           MessageBoxDefaultButton.Button1, 0);
                    return;
                }
                textBoxFilePath.Text = ofd.FileName;
            }

        }

        private void buttonDownload_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxFilePath.Text))
            {
                MessageBox.Show("Can't open the download file", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!OpenSerialPort())
            {
                MessageBox.Show("Open UART port error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Control.CheckForIllegalCrossThreadCalls = false;
            Thread newth = new System.Threading.Thread(new System.Threading.ThreadStart(DownloadThreadRS232));
            newth.CurrentCulture = Thread.CurrentThread.CurrentCulture;
            newth.CurrentUICulture = Thread.CurrentThread.CurrentUICulture;
            newth.Start();
        }
    }
}
