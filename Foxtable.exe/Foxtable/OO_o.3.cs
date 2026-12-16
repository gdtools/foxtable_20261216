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
	// Token: 0x02000407 RID: 1031
	[ProvideProperty("PrintBorder", typeof(Control))]
	[ProvideProperty("PrintRowNumber", typeof(Control))]
	[ProvideProperty("NewPage", typeof(Control))]
	[ProvideProperty("Printable", typeof(Control))]
	[ProvideProperty("MinRows", typeof(Control))]
	[ProvideProperty("MaxRows", typeof(Control))]
	internal class OO_o : Component, IExtenderProvider
	{
		// Token: 0x06004382 RID: 17282 RVA: 0x001EFD50 File Offset: 0x001EDF50
		public OO_o()
		{
			this.PrintableValues = new Hashtable();
			this.MinRowsValues = new Hashtable();
			this.MaxRowsValues = new Hashtable();
			this.PrintRowNumberValues = new Hashtable();
			this.NewPageValues = new Hashtable();
			this.O_o0_o.O_. = new Hashtable();
		}

		// Token: 0x06004383 RID: 17283 RVA: 0x001EFDA8 File Offset: 0x001EDFA8
		internal bool CanExtend(object extendee)
		{
			return extendee is System.Windows.Forms.Label || extendee is C1TextBox || extendee is C1FlexGrid || (extendee is CheckBox || extendee is RadioButton || extendee is Oo0oO) || (extendee is CustomPictureBox || extendee is C1Chart || extendee is LineControl) || (extendee is O_00_0 || extendee is PictureViewer);
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x001EFE20 File Offset: 0x001EE020
		internal bool GetPrintable(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.PrintableValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x001EFE50 File Offset: 0x001EE050
		internal bool <<EMPTY_NAME>>(Control A_0)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.O_o0_o.O_.[A_0]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x001EFE80 File Offset: 0x001EE080
		internal bool GetNewPage(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.NewPageValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x001EFEAE File Offset: 0x001EE0AE
		internal void SetPrintable(Control ctl, bool Value)
		{
			this.PrintableValues[ctl] = Value;
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x001EFEC2 File Offset: 0x001EE0C2
		internal void <<EMPTY_NAME>>(Control A_0, bool A_1)
		{
			this.O_o0_o.O_.[A_0] = A_1;
		}

		// Token: 0x06004389 RID: 17289 RVA: 0x001EFED6 File Offset: 0x001EE0D6
		internal void SetNewPage(Control ctl, bool Value)
		{
			this.NewPageValues[ctl] = Value;
		}

		// Token: 0x0600438A RID: 17290 RVA: 0x001EFEEC File Offset: 0x001EE0EC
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

		// Token: 0x0600438B RID: 17291 RVA: 0x001EFF1C File Offset: 0x001EE11C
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

		// Token: 0x0600438C RID: 17292 RVA: 0x001EFF4A File Offset: 0x001EE14A
		internal void SetMinRows(Control ctl, int Value)
		{
			this.MinRowsValues[ctl] = Value;
		}

		// Token: 0x0600438D RID: 17293 RVA: 0x001EFF5E File Offset: 0x001EE15E
		internal void SetMaxRows(Control ctl, int Value)
		{
			this.MaxRowsValues[ctl] = Value;
		}

		// Token: 0x0600438E RID: 17294 RVA: 0x001EFF74 File Offset: 0x001EE174
		internal bool GetPrintRowNumber(Control ctl)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.PrintRowNumberValues[ctl]);
			return objectValue != null && Conversions.ToBoolean(objectValue);
		}

		// Token: 0x0600438F RID: 17295 RVA: 0x001EFFA2 File Offset: 0x001EE1A2
		internal void SetPrintRowNumber(Control ctl, bool Value)
		{
			this.PrintRowNumberValues[ctl] = Value;
		}

		// Token: 0x06004390 RID: 17296 RVA: 0x001EFFB8 File Offset: 0x001EE1B8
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

		// Token: 0x06004391 RID: 17297 RVA: 0x001F0010 File Offset: 0x001EE210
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

		// Token: 0x06004392 RID: 17298 RVA: 0x001F00BC File Offset: 0x001EE2BC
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

		// Token: 0x04001BC2 RID: 7106
		private Hashtable PrintableValues;

		// Token: 0x04001BC3 RID: 7107
		private Hashtable MinRowsValues;

		// Token: 0x04001BC4 RID: 7108
		private Hashtable MaxRowsValues;

		// Token: 0x04001BC5 RID: 7109
		private Hashtable PrintRowNumberValues;

		// Token: 0x04001BC6 RID: 7110
		private Hashtable NewPageValues;

		// Token: 0x04001BC7 RID: 7111
		private Hashtable <<EMPTY_NAME>>;
	}
}
