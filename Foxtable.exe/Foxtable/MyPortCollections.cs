using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using Foxtable.My;

namespace Foxtable
{
	// Token: 0x020004D0 RID: 1232
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("1968")]
	public class MyPortCollections : Dictionary<string, Port>
	{
		// Token: 0x06005174 RID: 20852 RVA: 0x00244C0C File Offset: 0x00242E0C
		public void Add(string PortName)
		{
			if (!base.ContainsKey(PortName))
			{
				Port port = new Port();
				port.PortName = PortName;
				port.ReadTimeout = 500;
				port.WriteTimeout = 500;
				port.DataReceived += this.ooo_.OO00.;
				base.Add(PortName, port);
			}
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00244C60 File Offset: 0x00242E60
		public new void Remove(string PortName)
		{
			if (base.ContainsKey(PortName))
			{
				Port port = base[PortName];
				port.DataReceived -= this.ooo_.OO00.;
				if (port.IsOpen)
				{
					port.Close();
				}
				base.Remove(PortName);
			}
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00244CA8 File Offset: 0x00242EA8
		public new void Clear()
		{
			try
			{
				foreach (string key in base.Keys)
				{
					Port port = base[key];
					port.DataReceived -= this.ooo_.OO00.;
					if (port.IsOpen)
					{
						port.Close();
					}
				}
			}
			finally
			{
				Dictionary<string, Port>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			base.Clear();
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x00244D24 File Offset: 0x00242F24
		public bool Contains(string PortName)
		{
			return base.ContainsKey(PortName);
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x00244D30 File Offset: 0x00242F30
		private void <<EMPTY_NAME>>(object A_0, SerialDataReceivedEventArgs A_1)
		{
			MyPortCollections.ReceiveDataMethod method = new MyPortCollections.ReceiveDataMethod(this.O_0_O0._o.);
			if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				Main.O0.oOO00..Invoke(method, new object[]
				{
					(Port)A_0
				});
			}
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x00244D78 File Offset: 0x00242F78
		private void <<EMPTY_NAME>>(Port A_0)
		{
			DataReceivedEventArgs dataReceivedEventArgs = new DataReceivedEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "DataReceived", new object[]
			{
				dataReceivedEventArgs
			}, false, "串口监视器", false);
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x0600517A RID: 20858 RVA: 0x00244DAD File Offset: 0x00242FAD
		public List<string> PortNames
		{
			get
			{
				List<string> list = new List<string>();
				list.AddRange(c.oo0o__o00O._.().Ports.SerialPortNames);
				return list;
			}
		}

		// Token: 0x020004D2 RID: 1234
		// (Invoke) Token: 0x06005184 RID: 20868
		public delegate void ReceiveDataMethod(Port A_0);
	}
}
