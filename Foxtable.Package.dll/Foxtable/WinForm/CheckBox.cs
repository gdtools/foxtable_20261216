using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000507 RID: 1287
	[ComVisible(true)]
	public class CheckBox : Control, O_OooOo0_
	{
		// Token: 0x060053CA RID: 21450 RVA: 0x0021E962 File Offset: 0x0021CB62
		internal CheckBox(CustomCheckBox A_0) : base(A_0, ControlTypeEnum.CheckBox)
		{
			this.O_0.OoOOo0_. = A_0;
		}

		// Token: 0x170013B5 RID: 5045
		// (get) Token: 0x060053CB RID: 21451 RVA: 0x0021E973 File Offset: 0x0021CB73
		// (set) Token: 0x060053CC RID: 21452 RVA: 0x0021E97C File Offset: 0x0021CB7C
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O_0.OoOOo0_..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.CheckBox, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.O_0.OoOOo0_..DataBindings.Add("Checked", OO_00oOO.Vars.VariableTable, text);
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Checked", value);
							if (binding != null)
							{
								this.O_0.OoOOo0_..DataBindings.Add(binding);
							}
						}
					}
				}
			}
		}

		// Token: 0x170013B6 RID: 5046
		// (get) Token: 0x060053CD RID: 21453 RVA: 0x0021EA51 File Offset: 0x0021CC51
		// (set) Token: 0x060053CE RID: 21454 RVA: 0x0021EA5E File Offset: 0x0021CC5E
		public string Text
		{
			get
			{
				return this.O_0.OoOOo0_..Text;
			}
			set
			{
				this.O_0.OoOOo0_..Text = value;
			}
		}

		// Token: 0x170013B7 RID: 5047
		// (get) Token: 0x060053CF RID: 21455 RVA: 0x0021EA6C File Offset: 0x0021CC6C
		// (set) Token: 0x060053D0 RID: 21456 RVA: 0x0021EA79 File Offset: 0x0021CC79
		[o_00__("0749")]
		public override BooleanEnum ReadOnly
		{
			get
			{
				return this.O_0.OoOOo0_..ReadOnly;
			}
			set
			{
				this.O_0.OoOOo0_..ReadOnly = value;
			}
		}

		// Token: 0x170013B8 RID: 5048
		// (get) Token: 0x060053D1 RID: 21457 RVA: 0x0021EA87 File Offset: 0x0021CC87
		// (set) Token: 0x060053D2 RID: 21458 RVA: 0x0021EA94 File Offset: 0x0021CC94
		[o_00__("1882")]
		public Appearance Appearance
		{
			get
			{
				return this.O_0.OoOOo0_..Appearance;
			}
			set
			{
				this.O_0.OoOOo0_..Appearance = value;
			}
		}

		// Token: 0x170013B9 RID: 5049
		// (get) Token: 0x060053D3 RID: 21459 RVA: 0x0021EAA2 File Offset: 0x0021CCA2
		// (set) Token: 0x060053D4 RID: 21460 RVA: 0x0021EAB4 File Offset: 0x0021CCB4
		[o_00__("0777")]
		public bool Checked
		{
			get
			{
				return Conversions.ToBoolean(this.O_0.OoOOo0_..Checked);
			}
			set
			{
				this.O_0.OoOOo0_..Checked = value;
			}
		}

		// Token: 0x170013BA RID: 5050
		// (get) Token: 0x060053D5 RID: 21461 RVA: 0x0021EAC7 File Offset: 0x0021CCC7
		// (set) Token: 0x060053D6 RID: 21462 RVA: 0x0021EAD4 File Offset: 0x0021CCD4
		public VisualStyle VisualStyle
		{
			get
			{
				return this.O_0.OoOOo0_..VisualStyleBaseStyle;
			}
			set
			{
				this.O_0.OoOOo0_..VisualStyle = value;
				this.O_0.OoOOo0_..VisualStyleBaseStyle = value;
			}
		}

		// Token: 0x170013BB RID: 5051
		// (get) Token: 0x060053D7 RID: 21463 RVA: 0x0021EAEE File Offset: 0x0021CCEE
		// (set) Token: 0x060053D8 RID: 21464 RVA: 0x0021EAFB File Offset: 0x0021CCFB
		[o_00__("1878")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.O_0.OoOOo0_..TextAlign;
			}
			set
			{
				this.O_0.OoOOo0_..TextAlign = value;
			}
		}

		// Token: 0x170013BC RID: 5052
		// (get) Token: 0x060053D9 RID: 21465 RVA: 0x0021EB09 File Offset: 0x0021CD09
		// (set) Token: 0x060053DA RID: 21466 RVA: 0x0021EB16 File Offset: 0x0021CD16
		[o_00__("1879")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.O_0.OoOOo0_..CheckAlign;
			}
			set
			{
				this.O_0.OoOOo0_..CheckAlign = value;
			}
		}

		// Token: 0x170013BD RID: 5053
		// (get) Token: 0x060053DB RID: 21467 RVA: 0x0021EB24 File Offset: 0x0021CD24
		// (set) Token: 0x060053DC RID: 21468 RVA: 0x0021EB27 File Offset: 0x0021CD27
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.O_0.OoOOo0_..Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x170013BE RID: 5054
		// (get) Token: 0x060053DD RID: 21469 RVA: 0x0021EB3A File Offset: 0x0021CD3A
		// (set) Token: 0x060053DE RID: 21470 RVA: 0x0021EB47 File Offset: 0x0021CD47
		[o_00__("1880")]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.O_0.OoOOo0_..ImageAlign;
			}
			set
			{
				this.O_0.OoOOo0_..ImageAlign = value;
			}
		}

		// Token: 0x170013BF RID: 5055
		// (get) Token: 0x060053DF RID: 21471 RVA: 0x0021EB55 File Offset: 0x0021CD55
		// (set) Token: 0x060053E0 RID: 21472 RVA: 0x0021EB62 File Offset: 0x0021CD62
		[o_00__("1881")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.O_0.OoOOo0_..TextImageRelation;
			}
			set
			{
				this.O_0.OoOOo0_..TextImageRelation = value;
			}
		}

		// Token: 0x170013C0 RID: 5056
		// (get) Token: 0x060053E1 RID: 21473 RVA: 0x0021EB70 File Offset: 0x0021CD70
		// (set) Token: 0x060053E2 RID: 21474 RVA: 0x0021EB7D File Offset: 0x0021CD7D
		[o_00__("0780")]
		public Image Image
		{
			get
			{
				return this.O_0.OoOOo0_..Image;
			}
			set
			{
				this.O_0.OoOOo0_..Image = value;
			}
		}

		// Token: 0x060053E3 RID: 21475 RVA: 0x0021EB8B File Offset: 0x0021CD8B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x040021DE RID: 8670
		private CustomCheckBox <<EMPTY_NAME>>;
	}
}
