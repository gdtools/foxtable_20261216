using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using Foxtable.My;

namespace Foxtable
{
	// Token: 0x020004BD RID: 1213
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("1968")]
	public class MyPortCollections : Dictionary<string, Port>
	{
		// Token: 0x06004E8A RID: 20106 RVA: 0x00209384 File Offset: 0x00207584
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

		// Token: 0x06004E8B RID: 20107 RVA: 0x002093D8 File Offset: 0x002075D8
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

		// Token: 0x06004E8C RID: 20108 RVA: 0x00209420 File Offset: 0x00207620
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

		// Token: 0x06004E8D RID: 20109 RVA: 0x0020949C File Offset: 0x0020769C
		public bool Contains(string PortName)
		{
			return base.ContainsKey(PortName);
		}

		// Token: 0x06004E8E RID: 20110 RVA: 0x002094A8 File Offset: 0x002076A8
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

		// Token: 0x06004E8F RID: 20111 RVA: 0x002094F0 File Offset: 0x002076F0
		private void <<EMPTY_NAME>>(Port A_0)
		{
			DataReceivedEventArgs dataReceivedEventArgs = new DataReceivedEventArgs(A_0);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "DataReceived", new object[]
			{
				dataReceivedEventArgs
			}, false, "串口监视器", false);
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x06004E90 RID: 20112 RVA: 0x00209525 File Offset: 0x00207725
		public List<string> PortNames
		{
			get
			{
				List<string> list = new List<string>();
				list.AddRange(c.oo0o__o00O._.().Ports.SerialPortNames);
				return list;
			}
		}

		// Token: 0x020004BF RID: 1215
		// (Invoke) Token: 0x06004E9A RID: 20122
		public delegate void ReceiveDataMethod(Port A_0);
	}
}
