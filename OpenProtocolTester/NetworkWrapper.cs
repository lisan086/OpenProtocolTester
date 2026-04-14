using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace OpenProtocolTester
{
	// Token: 0x02000005 RID: 5
	internal class NetworkWrapper
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00006894 File Offset: 0x00004A94
		public void Connect(string ip, int port, int timeout)
		{
			this.m_TcpClient = new TcpClient();
			this.m_TcpClient.SendTimeout = 2000;
			this.m_TcpClient.NoDelay = true;
			if (!this.m_TcpClient.ConnectAsync(ip, port).Wait(timeout))
			{
				throw new TimeoutException("Unable to connect.");
			}
			this.m_NetworkStream = this.m_TcpClient.GetStream();
			this.m_Reader = new BinaryReader(this.m_NetworkStream);
			this.m_Writer = new BinaryWriter(this.m_NetworkStream);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00006921 File Offset: 0x00004B21
		public void Close()
		{
			this.m_TcpClient.Close();
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00006930 File Offset: 0x00004B30
		public bool IsConnected()
		{
			return this.m_TcpClient.Connected;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000694D File Offset: 0x00004B4D
		public void Write(byte[] message)
		{
			this.m_Writer.Write(message);
			this.m_Writer.Flush();
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000696C File Offset: 0x00004B6C
		public void Write(string text)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(text);
			this.m_Writer.Write(bytes);
			this.m_Writer.Write(0);
			this.m_Writer.Flush();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000069AC File Offset: 0x00004BAC
		public byte[] ReadBinary(int length)
		{
			return this.m_Reader.ReadBytes(length);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000069CC File Offset: 0x00004BCC
		public byte[] ReadMessage()
		{
			byte[] array = new byte[10000];
			int i = 0;
			while (i < array.Length)
			{
				if ((array[i++] = this.m_Reader.ReadByte()) == 0)
				{
					break;
				}
			}
			Array.Resize<byte>(ref array, i);
			return array;
		}

		// Token: 0x04000055 RID: 85
		private TcpClient m_TcpClient = null;

		// Token: 0x04000056 RID: 86
		private NetworkStream m_NetworkStream = null;

		// Token: 0x04000057 RID: 87
		private BinaryWriter m_Writer = null;

		// Token: 0x04000058 RID: 88
		private BinaryReader m_Reader = null;
	}
}
