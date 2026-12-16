using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Chart;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003F7 RID: 1015
	[ProvideProperty("Printable", typeof(Control))]
	[ProvideProperty("NewPage", typeof(Control))]
	[ProvideProperty("MaxRows", typeof(Control))]
	[ProvideProperty("PrintBorder", typeof(Control))]
	[ProvideProperty("PrintRowNumber", typeof(Control))]
	[ProvideProperty("MinRows", typeof(Control))]
	internal class OO_o : Component, IExtenderProvider
	{
		// Token: 0x060040D3 RID: 16595 RVA: 0x001C0064 File Offset: 0x001BE264
		public OO_o()
		{
			this.PrintableValues = new Hashtable();
			this.MinRowsValues = new Hashtable();
			this.MaxRowsValues = new Hashtable();
			this.PrintRowNumberValues = new Hashtable();
			this.NewPageValues = new Hashtable();
			this.O_o0_o.O_. = new Hashtable();
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x001C00BC File Offset: 0x001BE2BC
		internal bool CanExtend(object extendee)
		{
			return extendee is System.Windows.Forms.Label || extendee is C1TextBox || extendee is C1FlexGrid || (extendee is CheckBox || extendee is RadioButton || extendee is Oo0oO) || (extendee is CustomPictureBox || extendee is C1Chart || extendee is LineControl) || (extendee is O_00_0 || extendee is PictureViewer);
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x001C0134 File Offset: 0x001BE334
		internal bool GetPrintable(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.PrintableValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x001C0164 File Offset: 0x001BE364
		internal bool <<EMPTY_NAME>>(Control A_0)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.O_o0_o.O_.[A_0]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001C0194 File Offset: 0x001BE394
		internal bool GetNewPage(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.NewPageValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x001C01C2 File Offset: 0x001BE3C2
		internal void SetPrintable(Control ctl, bool Value)
		{
			this.PrintableValues[ctl] = Value;
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001C01D6 File Offset: 0x001BE3D6
		internal void <<EMPTY_NAME>>(Control A_0, bool A_1)
		{
			this.O_o0_o.O_.[A_0] = A_1;
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x001C01EA File Offset: 0x001BE3EA
		internal void SetNewPage(Control ctl, bool Value)
		{
			this.NewPageValues[ctl] = Value;
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x001C0200 File Offset: 0x001BE400
		internal int GetMinRows(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.MinRowsValues[ctl]);
			int result;
			if (objectValue == null)
			{
				result = 0;
			}
			else
			{
				result = Conversions.ToInteger(objectValue);
			}
			return result;
		}

		// Token: 0x060040DC RID: 16604 RVA: 0x001C0230 File Offset: 0x001BE430
		internal int GetMaxRows(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.MaxRowsValues[ctl]);
			int result;
			if (objectValue == null)
			{
				result = 0;
			}
			else
			{
				result = Conversions.ToInteger(objectValue);
			}
			return result;
		}

		// Token: 0x060040DD RID: 16605 RVA: 0x001C025E File Offset: 0x001BE45E
		internal void SetMinRows(Control ctl, int Value)
		{
			this.MinRowsValues[ctl] = Value;
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x001C0272 File Offset: 0x001BE472
		internal void SetMaxRows(Control ctl, int Value)
		{
			this.MaxRowsValues[ctl] = Value;
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x001C0288 File Offset: 0x001BE488
		internal bool GetPrintRowNumber(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.PrintRowNumberValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x001C02B6 File Offset: 0x001BE4B6
		internal void SetPrintRowNumber(Control ctl, bool Value)
		{
			this.PrintRowNumberValues[ctl] = Value;
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x001C02CC File Offset: 0x001BE4CC
		internal void Clear()
		{
			this.PrintableValues.Clear();
			this.NewPageValues.Clear();
			this.MinRowsValues.Clear();
			this.MaxRowsValues.Clear();
			this.PrintRowNumberValues.Clear();
			this.O_o0_o.O_..Clear();
			base.Dispose();
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x001C0324 File Offset: 0x001BE524
		internal void Remove(Control ctl)
		{
			if (this.PrintableValues.ContainsKey(ctl))
			{
				this.PrintableValues.Remove(ctl);
			}
			if (this.NewPageValues.ContainsKey(ctl))
			{
				this.NewPageValues.Remove(ctl);
			}
			if (this.MinRowsValues.ContainsKey(ctl))
			{
				this.MinRowsValues.Remove(ctl);
			}
			if (this.MaxRowsValues.ContainsKey(ctl))
			{
				this.MaxRowsValues.Remove(ctl);
			}
			if (this.PrintRowNumberValues.ContainsKey(ctl))
			{
				this.PrintRowNumberValues.Remove(ctl);
			}
			if (this.O_o0_o.O_..ContainsKey(ctl))
			{
				this.O_o0_o.O_..Remove(ctl);
			}
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x001C03D0 File Offset: 0x001BE5D0
		internal void Refresh()
		{
			List<Control> list = new List<Control>();
			try
			{
				foreach (object obj in this.PrintableValues.Keys)
				{
					Control control = (Control)obj;
					if (control.FindForm() == null)
					{
						list.Add(control);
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
			try
			{
				foreach (Control ctl in list)
				{
					this.Remove(ctl);
				}
			}
			finally
			{
				List<Control>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x04001AED RID: 6893
		private Hashtable PrintableValues;

		// Token: 0x04001AEE RID: 6894
		private Hashtable MinRowsValues;

		// Token: 0x04001AEF RID: 6895
		private Hashtable MaxRowsValues;

		// Token: 0x04001AF0 RID: 6896
		private Hashtable PrintRowNumberValues;

		// Token: 0x04001AF1 RID: 6897
		private Hashtable NewPageValues;

		// Token: 0x04001AF2 RID: 6898
		private Hashtable <<EMPTY_NAME>>;
	}
}
