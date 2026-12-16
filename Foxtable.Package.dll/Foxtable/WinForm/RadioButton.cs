using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000522 RID: 1314
	[ComVisible(true)]
	public class RadioButton : Control, O_OooOo0_
	{
		// Token: 0x0600563A RID: 22074 RVA: 0x002231AA File Offset: 0x002213AA
		internal RadioButton(O0o0oOooOo_ A_0) : base(A_0, ControlTypeEnum.RadioButton)
		{
			this.oO.000o_oOO. = A_0;
		}

		// Token: 0x170014D3 RID: 5331
		// (get) Token: 0x0600563B RID: 22075 RVA: 0x002231BB File Offset: 0x002213BB
		// (set) Token: 0x0600563C RID: 22076 RVA: 0x002231C4 File Offset: 0x002213C4
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO.000o_oOO..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.RadioButton, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO.000o_oOO..DataBindings.Add("Checked", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Checked", value);
							if (binding != null)
							{
								this.oO.000o_oOO..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x170014D4 RID: 5332
		// (get) Token: 0x0600563D RID: 22077 RVA: 0x00223299 File Offset: 0x00221499
		// (set) Token: 0x0600563E RID: 22078 RVA: 0x002232A6 File Offset: 0x002214A6
		public string Text
		{
			get
			{
				return this.oO.000o_oOO..Text;
			}
			set
			{
				this.oO.000o_oOO..Text = value;
			}
		}

		// Token: 0x170014D5 RID: 5333
		// (get) Token: 0x0600563F RID: 22079 RVA: 0x002232B4 File Offset: 0x002214B4
		// (set) Token: 0x06005640 RID: 22080 RVA: 0x002232C1 File Offset: 0x002214C1
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.oO.000o_oOO..o0.0o000o.();
			}
			set
			{
				this.oO.000o_oOO..o0.0o000o.(value);
			}
		}

		// Token: 0x170014D6 RID: 5334
		// (get) Token: 0x06005641 RID: 22081 RVA: 0x002232CF File Offset: 0x002214CF
		// (set) Token: 0x06005642 RID: 22082 RVA: 0x002232DC File Offset: 0x002214DC
		[o_00__("1883")]
		public Appearance Appearance
		{
			get
			{
				return this.oO.000o_oOO..Appearance;
			}
			set
			{
				this.oO.000o_oOO..Appearance = value;
			}
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x06005643 RID: 22083 RVA: 0x002232EA File Offset: 0x002214EA
		// (set) Token: 0x06005644 RID: 22084 RVA: 0x002232FC File Offset: 0x002214FC
		public bool Checked
		{
			get
			{
				return Conversions.ToBoolean(this.oO.000o_oOO..Checked);
			}
			set
			{
				this.oO.000o_oOO..Checked = value;
			}
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x06005645 RID: 22085 RVA: 0x0022330F File Offset: 0x0022150F
		// (set) Token: 0x06005646 RID: 22086 RVA: 0x0022331C File Offset: 0x0022151C
		[o_00__("1884")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.oO.000o_oOO..TextAlign;
			}
			set
			{
				this.oO.000o_oOO..TextAlign = value;
			}
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06005647 RID: 22087 RVA: 0x0022332A File Offset: 0x0022152A
		// (set) Token: 0x06005648 RID: 22088 RVA: 0x00223337 File Offset: 0x00221537
		[o_00__("1885")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.oO.000o_oOO..CheckAlign;
			}
			set
			{
				this.oO.000o_oOO..CheckAlign = value;
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06005649 RID: 22089 RVA: 0x00223345 File Offset: 0x00221545
		// (set) Token: 0x0600564A RID: 22090 RVA: 0x00223348 File Offset: 0x00221548
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.oO.000o_oOO..Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x0600564B RID: 22091 RVA: 0x0022335B File Offset: 0x0022155B
		// (set) Token: 0x0600564C RID: 22092 RVA: 0x00223368 File Offset: 0x00221568
		[o_00__("1886")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.oO.000o_oOO..ImageAlign;
			}
			set
			{
				this.oO.000o_oOO..ImageAlign = value;
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x0600564D RID: 22093 RVA: 0x00223376 File Offset: 0x00221576
		// (set) Token: 0x0600564E RID: 22094 RVA: 0x00223383 File Offset: 0x00221583
		[o_00__("1887")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.oO.000o_oOO..TextImageRelation;
			}
			set
			{
				this.oO.000o_oOO..TextImageRelation = value;
			}
		}

		// Token: 0x170014DD RID: 5341
		// (get) Token: 0x0600564F RID: 22095 RVA: 0x00223391 File Offset: 0x00221591
		// (set) Token: 0x06005650 RID: 22096 RVA: 0x0022339E File Offset: 0x0022159E
		[o_00__("0786")]
		public Image Image
		{
			get
			{
				return this.oO.000o_oOO..Image;
			}
			set
			{
				this.oO.000o_oOO..Image = value;
			}
		}

		// Token: 0x06005651 RID: 22097 RVA: 0x002233AC File Offset: 0x002215AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x04002238 RID: 8760
		private O0o0oOooOo_ <<EMPTY_NAME>>;
	}
}
