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
	// Token: 0x0200050A RID: 1290
	[ComVisible(true)]
	public class Gauges : Control
	{
		// Token: 0x0600543B RID: 21563 RVA: 0x0025783A File Offset: 0x00255A3A
		internal Gauges(oO0O A_0) : base(A_0, ControlTypeEnum.Gauges)
		{
		}

		// Token: 0x1700128C RID: 4748
		// (set) Token: 0x0600543C RID: 21564 RVA: 0x00257848 File Offset: 0x00255A48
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

		// Token: 0x1700128D RID: 4749
		// (get) Token: 0x0600543D RID: 21565 RVA: 0x00257874 File Offset: 0x00255A74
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

		// Token: 0x1700128E RID: 4750
		// (get) Token: 0x0600543E RID: 21566 RVA: 0x002578D8 File Offset: 0x00255AD8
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

		// Token: 0x1700128F RID: 4751
		// (get) Token: 0x0600543F RID: 21567 RVA: 0x0025793B File Offset: 0x00255B3B
		// (set) Token: 0x06005440 RID: 21568 RVA: 0x00257958 File Offset: 0x00255B58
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

		// Token: 0x17001290 RID: 4752
		// (get) Token: 0x06005441 RID: 21569 RVA: 0x00257978 File Offset: 0x00255B78
		public GaugeCollection Gauges
		{
			get
			{
				return ((C1Gauge)base.BaseControl).Gauges;
			}
		}

		// Token: 0x17001291 RID: 4753
		// (get) Token: 0x06005442 RID: 21570 RVA: 0x0025798A File Offset: 0x00255B8A
		// (set) Token: 0x06005443 RID: 21571 RVA: 0x0025798D File Offset: 0x00255B8D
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

		// Token: 0x17001292 RID: 4754
		// (get) Token: 0x06005444 RID: 21572 RVA: 0x002579A0 File Offset: 0x00255BA0
		// (set) Token: 0x06005445 RID: 21573 RVA: 0x002579AD File Offset: 0x00255BAD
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

		// Token: 0x06005446 RID: 21574 RVA: 0x002579BC File Offset: 0x00255BBC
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

		// Token: 0x06005447 RID: 21575 RVA: 0x00257A20 File Offset: 0x00255C20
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

		// Token: 0x06005448 RID: 21576 RVA: 0x00257AA8 File Offset: 0x00255CA8
		public void ClearControl()
		{
			for (int i = base.BaseControl.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = base.BaseControl.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(base.BaseControl.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(base.BaseControl);
		}

		// Token: 0x17001293 RID: 4755
		// (get) Token: 0x06005449 RID: 21577 RVA: 0x00257B00 File Offset: 0x00255D00
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(base.BaseControl);
			}
		}
	}
}
