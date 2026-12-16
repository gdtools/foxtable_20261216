using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Management;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000032 RID: 50
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class HardWare
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000045CE File Offset: 0x000027CE
		public HardWare()
		{
			this._BaseBoard = new BaseBoard();
			this._Bios = new Bios();
			this._CPU = new CPU();
			this._Disk = new Disk();
			this._Disk2 = new Disk();
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000460D File Offset: 0x0000280D
		public BaseBoard BaseBoard
		{
			get
			{
				return this._BaseBoard;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00004615 File Offset: 0x00002815
		public Bios Bios
		{
			get
			{
				return this._Bios;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000052 RID: 82 RVA: 0x0000461D File Offset: 0x0000281D
		public CPU CPU
		{
			get
			{
				return this._CPU;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00004625 File Offset: 0x00002825
		public Disk Disk
		{
			get
			{
				return this._Disk;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000054 RID: 84 RVA: 0x0000462D File Offset: 0x0000282D
		public Disk Disk2
		{
			get
			{
				return this._Disk2;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00004635 File Offset: 0x00002835
		public bool Ready
		{
			get
			{
				return this._Ready;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00004640 File Offset: 0x00002840
		public Dictionary<string, string> SharePath
		{
			get
			{
				Dictionary<string, string> dictionary = new Dictionary<string, string>();
				ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select * from win32_share");
				try
				{
					foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
					{
						ManagementObject managementObject = (ManagementObject)managementBaseObject;
						dictionary.Add(managementObject["Name"].ToString(), managementObject["Path"].ToString());
					}
				}
				finally
				{
					ManagementObjectCollection.ManagementObjectEnumerator enumerator;
					if (enumerator != null)
					{
						((IDisposable)enumerator).Dispose();
					}
				}
				return dictionary;
			}
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000046C4 File Offset: 0x000028C4
		public void initialize()
		{
			if (!this._Ready)
			{
				this._Ready = true;
				try
				{
					ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
					try
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator();
						if (enumerator.MoveNext())
						{
							ManagementObject managementObject = (ManagementObject)enumerator.Current;
							if (managementObject["Name"] != null)
							{
								this.CPU.Name = managementObject["Name"].ToString();
							}
							if (managementObject["Manufacturer"] != null)
							{
								this.CPU.Manufacturer = managementObject["Manufacturer"].ToString();
							}
							if (managementObject["ProcessorId"] != null)
							{
								this.CPU.ProcessorId = managementObject["ProcessorId"].ToString();
							}
							if (managementObject["Description"] != null)
							{
								this.CPU.Description = managementObject["Description"].ToString();
							}
						}
					}
					finally
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator;
						if (enumerator != null)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
					managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_DiskDrive");
					try
					{
						foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
						{
							ManagementObject managementObject2 = (ManagementObject)managementBaseObject;
							if (Operators.CompareString(this.Disk.Model, "", true) == 0)
							{
								if (managementObject2["Model"] != null)
								{
									this.Disk.Model = managementObject2["Model"].ToString();
								}
								if (managementObject2["Signature"] != null)
								{
									this.Disk.Signature = managementObject2["Signature"].ToString();
								}
							}
							else
							{
								if (Operators.CompareString(this.Disk2.Model, "", true) != 0)
								{
									break;
								}
								if (managementObject2["Model"] != null)
								{
									this.Disk2.Model = managementObject2["Model"].ToString();
								}
								if (managementObject2["Signature"] != null)
								{
									this.Disk2.Signature = managementObject2["Signature"].ToString();
								}
							}
						}
					}
					finally
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator2;
						if (enumerator2 != null)
						{
							((IDisposable)enumerator2).Dispose();
						}
					}
					managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_BIOS");
					try
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator3 = managementObjectSearcher.Get().GetEnumerator();
						if (enumerator3.MoveNext())
						{
							ManagementObject managementObject3 = (ManagementObject)enumerator3.Current;
							if (managementObject3["Manufacturer"] != null)
							{
								this.Bios.Manufacturer = managementObject3["Manufacturer"].ToString();
							}
							if (managementObject3["SerialNumber"] != null)
							{
								this.Bios.SerialNumber = managementObject3["SerialNumber"].ToString();
							}
						}
					}
					finally
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator3;
						if (enumerator3 != null)
						{
							((IDisposable)enumerator3).Dispose();
						}
					}
					managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard");
					try
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator4 = managementObjectSearcher.Get().GetEnumerator();
						if (enumerator4.MoveNext())
						{
							ManagementObject managementObject4 = (ManagementObject)enumerator4.Current;
							if (managementObject4["Manufacturer"] != null)
							{
								this.BaseBoard.Manufacturer = managementObject4["Manufacturer"].ToString();
							}
							if (managementObject4["SerialNumber"] != null)
							{
								this.BaseBoard.SerialNumber = managementObject4["SerialNumber"].ToString();
							}
							if (managementObject4["Product"] != null)
							{
								this.BaseBoard.Product = managementObject4["Product"].ToString();
							}
						}
					}
					finally
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator4;
						if (enumerator4 != null)
						{
							((IDisposable)enumerator4).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.ToString(), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				this.ok = true;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public static int GetOSBit()
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_Processor");
			string s = string.Empty;
			try
			{
				foreach (ManagementBaseObject managementBaseObject in managementObjectSearcher.Get())
				{
					s = ((ManagementObject)managementBaseObject)["AddressWidth"].ToString();
				}
			}
			finally
			{
				ManagementObjectCollection.ManagementObjectEnumerator enumerator;
				if (enumerator != null)
				{
					((IDisposable)enumerator).Dispose();
				}
			}
			return int.Parse(s);
		}

		// Token: 0x04000151 RID: 337
		private BaseBoard _BaseBoard;

		// Token: 0x04000152 RID: 338
		private Bios _Bios;

		// Token: 0x04000153 RID: 339
		private CPU _CPU;

		// Token: 0x04000154 RID: 340
		private Disk _Disk;

		// Token: 0x04000155 RID: 341
		private Disk _Disk2;

		// Token: 0x04000156 RID: 342
		private bool _Ready;

		// Token: 0x04000157 RID: 343
		public bool ok;
	}
}
