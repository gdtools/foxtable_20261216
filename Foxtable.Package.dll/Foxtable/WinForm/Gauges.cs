using System;
using System.Collections;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Xml;
using C1.Win.C1Gauge;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F7 RID: 1271
	[ComVisible(true)]
	public class Gauges : Control
	{
		// Token: 0x06005151 RID: 20817 RVA: 0x0021A982 File Offset: 0x00218B82
		internal Gauges(oO0O A_0) : base(A_0, ControlTypeEnum.Gauges)
		{
		}

		// Token: 0x17001287 RID: 4743
		// (set) Token: 0x06005152 RID: 20818 RVA: 0x0021A990 File Offset: 0x00218B90
		[Browsable(false)]
		public string Settings
		{
			set
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.LoadXml(value);
				((C1Gauge)base.BaseControl).Load(xmlDocument);
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x06005153 RID: 20819 RVA: 0x0021A9BC File Offset: 0x00218BBC
		public C1RadialGauge RadialGauge
		{
			get
			{
				C1Gauge c1Gauge = (C1Gauge)base.BaseControl;
				int num = c1Gauge.Gauges.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (c1Gauge.Gauges[i] is C1RadialGauge)
					{
						return (C1RadialGauge)c1Gauge.Gauges[i];
					}
				}
				throw new NullReferenceException();
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x06005154 RID: 20820 RVA: 0x0021AA20 File Offset: 0x00218C20
		public C1LinearGauge LinearGauge
		{
			get
			{
				C1Gauge c1Gauge = (C1Gauge)base.BaseControl;
				int num = c1Gauge.Gauges.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (c1Gauge.Gauges[i] is C1LinearGauge)
					{
						return (C1LinearGauge)c1Gauge.Gauges[i];
					}
				}
				throw new NullReferenceException();
			}
		}

		// Token: 0x1700128A RID: 4746
		// (get) Token: 0x06005155 RID: 20821 RVA: 0x0021AA83 File Offset: 0x00218C83
		// (set) Token: 0x06005156 RID: 20822 RVA: 0x0021AAA0 File Offset: 0x00218CA0
		public double Value
		{
			get
			{
				return ((C1Gauge)base.BaseControl).Gauges[0].Value;
			}
			set
			{
				((C1Gauge)base.BaseControl).Gauges[0].Value = value;
			}
		}

		// Token: 0x1700128B RID: 4747
		// (get) Token: 0x06005157 RID: 20823 RVA: 0x0021AAC0 File Offset: 0x00218CC0
		public GaugeCollection Gauges
		{
			get
			{
				return ((C1Gauge)base.BaseControl).Gauges;
			}
		}

		// Token: 0x1700128C RID: 4748
		// (get) Token: 0x06005158 RID: 20824 RVA: 0x0021AAD2 File Offset: 0x00218CD2
		// (set) Token: 0x06005159 RID: 20825 RVA: 0x0021AAD5 File Offset: 0x00218CD5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string BackGroundImageFile
		{
			get
			{
				return null;
			}
			set
			{
				base.BaseControl.BackgroundImage = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x0600515A RID: 20826 RVA: 0x0021AAE8 File Offset: 0x00218CE8
		// (set) Token: 0x0600515B RID: 20827 RVA: 0x0021AAF5 File Offset: 0x00218CF5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BaseControl.BackgroundImageLayout;
			}
			set
			{
				base.BaseControl.BackgroundImageLayout = value;
			}
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x0021AB04 File Offset: 0x00218D04
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			base.BaseControl.Controls.Add(Control.BaseControl);
			if (Control.BaseControl is oO0__0Oo0)
			{
				Table o.OoO00OOo0O0o. = ((oO0__0Oo0)Control.BaseControl).o.OoO00OOo0O0o.;
				if (o.OoO00OOo0O0o..TableType != TableTypeEnum.Normal || o.OoO00OOo0O0o..IsCopy)
				{
					o.OoO00OOo0O0o..o0000o0.00_.(true);
				}
			}
			Control.TopMost = true;
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x0021AB68 File Offset: 0x00218D68
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in base.BaseControl.Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(base.BaseControl.Controls, control);
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			O_0_OoOoO.OO0.Oo.(base.BaseControl);
		}

		// Token: 0x0600515E RID: 20830 RVA: 0x0021ABF0 File Offset: 0x00218DF0
		public void ClearControl()
		{
			for (int i = base.BaseControl.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = base.BaseControl.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(base.BaseControl.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(base.BaseControl);
		}

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x0600515F RID: 20831 RVA: 0x0021AC48 File Offset: 0x00218E48
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(base.BaseControl);
			}
		}
	}
}
