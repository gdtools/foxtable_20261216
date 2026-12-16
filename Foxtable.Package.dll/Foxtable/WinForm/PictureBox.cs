using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200051F RID: 1311
	[ComVisible(true)]
	public class PictureBox : Control, O_OooOo0_
	{
		// Token: 0x060055CF RID: 21967 RVA: 0x00222881 File Offset: 0x00220A81
		internal PictureBox(CustomPictureBox A_0) : base(A_0, ControlTypeEnum.PictureBox)
		{
			this.O00Oo._0Oo0. = 21;
			this.O00Oo._0Oo0. = A_0;
			this.O00Oo._0Oo0..AutoScroll = true;
			this.O00Oo._0Oo0..PictureBox1.Enabled = true;
		}

		// Token: 0x1700149D RID: 5277
		// (get) Token: 0x060055D0 RID: 21968 RVA: 0x002228B8 File Offset: 0x00220AB8
		// (set) Token: 0x060055D1 RID: 21969 RVA: 0x002228C0 File Offset: 0x00220AC0
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.O00Oo._0Oo0..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (value.StartsWith("全局变量."))
					{
						string text = value.Substring(value.IndexOf('.') + 1);
						if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
						{
							this.O00Oo._0Oo0..DataBindings.Add("ImageFile", OO_00oOO.Vars.VariableTable, text);
							return;
						}
					}
					else
					{
						Binding binding = OooOOoOOo.oooOoo.Oo.("ImageFile", value);
						if (binding != null)
						{
							binding.DataSourceUpdateMode = DataSourceUpdateMode.Never;
							this.O00Oo._0Oo0..DataBindings.Add(binding);
						}
					}
				}
			}
		}

		// Token: 0x1700149E RID: 5278
		// (get) Token: 0x060055D2 RID: 21970 RVA: 0x00222992 File Offset: 0x00220B92
		// (set) Token: 0x060055D3 RID: 21971 RVA: 0x0022299F File Offset: 0x00220B9F
		[o_00__("0814")]
		public Image Image
		{
			get
			{
				return this.O00Oo._0Oo0..Image;
			}
			set
			{
				this.O00Oo._0Oo0..Image = value;
			}
		}

		// Token: 0x1700149F RID: 5279
		// (get) Token: 0x060055D4 RID: 21972 RVA: 0x002229AD File Offset: 0x00220BAD
		// (set) Token: 0x060055D5 RID: 21973 RVA: 0x002229BA File Offset: 0x00220BBA
		[o_00__("0813")]
		public ImageSizeMode SizeMode
		{
			get
			{
				return this.O00Oo._0Oo0..SizeMode;
			}
			set
			{
				this.O00Oo._0Oo0..SizeMode = value;
			}
		}

		// Token: 0x170014A0 RID: 5280
		// (get) Token: 0x060055D6 RID: 21974 RVA: 0x002229C8 File Offset: 0x00220BC8
		// (set) Token: 0x060055D7 RID: 21975 RVA: 0x002229D5 File Offset: 0x00220BD5
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O00Oo._0Oo0..BorderStyle;
			}
			set
			{
				this.O00Oo._0Oo0..BorderStyle = value;
			}
		}

		// Token: 0x170014A1 RID: 5281
		// (get) Token: 0x060055D8 RID: 21976 RVA: 0x002229E3 File Offset: 0x00220BE3
		// (set) Token: 0x060055D9 RID: 21977 RVA: 0x002229F0 File Offset: 0x00220BF0
		public bool AutoScroll
		{
			get
			{
				return this.O00Oo._0Oo0..AutoScroll;
			}
			set
			{
				this.O00Oo._0Oo0..AutoScroll = value;
			}
		}

		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060055DA RID: 21978 RVA: 0x002229FE File Offset: 0x00220BFE
		// (set) Token: 0x060055DB RID: 21979 RVA: 0x00222A0B File Offset: 0x00220C0B
		public string ImageFile
		{
			get
			{
				return this.O00Oo._0Oo0..ImageFile;
			}
			set
			{
				this.O00Oo._0Oo0..ImageFile = value;
			}
		}

		// Token: 0x060055DC RID: 21980 RVA: 0x00222A1C File Offset: 0x00220C1C
		[o_00__("1912")]
		public void AddControl(Control Control)
		{
			this.O00Oo._0Oo0..PictureBox1.Controls.Add(Control.BaseControl);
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

		// Token: 0x060055DD RID: 21981 RVA: 0x00222A84 File Offset: 0x00220C84
		[o_00__("1912")]
		public void RemoveControl(string Name)
		{
			try
			{
				foreach (object obj in this.O00Oo._0Oo0..PictureBox1.Controls)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, Name, true) == 0)
					{
						O_0_OoOoO.O__o0O__oO._.(this.O00Oo._0Oo0..PictureBox1.Controls, control);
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
			O_0_OoOoO.OO0.Oo.(this.O00Oo._0Oo0..PictureBox1);
		}

		// Token: 0x060055DE RID: 21982 RVA: 0x00222B1C File Offset: 0x00220D1C
		public void ClearControl()
		{
			for (int i = this.O00Oo._0Oo0..PictureBox1.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.O00Oo._0Oo0..PictureBox1.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.O00Oo._0Oo0..PictureBox1.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.O00Oo._0Oo0..PictureBox1);
		}

		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060055DF RID: 21983 RVA: 0x00222B88 File Offset: 0x00220D88
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.O00Oo._0Oo0..PictureBox1);
			}
		}

		// Token: 0x060055E0 RID: 21984 RVA: 0x00222B9A File Offset: 0x00220D9A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060055E1 RID: 21985 RVA: 0x00222BA3 File Offset: 0x00220DA3
		// (set) Token: 0x060055E2 RID: 21986 RVA: 0x00222BAB File Offset: 0x00220DAB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Remote
		{
			get
			{
				return this.O00Oo._0Oo0.;
			}
			set
			{
				this.O00Oo._0Oo0. = value;
			}
		}

		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060055E3 RID: 21987 RVA: 0x00222BB4 File Offset: 0x00220DB4
		// (set) Token: 0x060055E4 RID: 21988 RVA: 0x00222BBC File Offset: 0x00220DBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Host
		{
			get
			{
				return this.Ooo_.O000oo0_.;
			}
			set
			{
				this.Ooo_.O000oo0_. = value;
			}
		}

		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060055E5 RID: 21989 RVA: 0x00222BC5 File Offset: 0x00220DC5
		// (set) Token: 0x060055E6 RID: 21990 RVA: 0x00222BCD File Offset: 0x00220DCD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Account
		{
			get
			{
				return this.O0._O00oOO.;
			}
			set
			{
				this.O0._O00oOO. = value;
			}
		}

		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060055E7 RID: 21991 RVA: 0x00222BD6 File Offset: 0x00220DD6
		// (set) Token: 0x060055E8 RID: 21992 RVA: 0x00222BDE File Offset: 0x00220DDE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Password
		{
			get
			{
				return this.O000.00o.;
			}
			set
			{
				this.O000.00o. = value;
			}
		}

		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x060055E9 RID: 21993 RVA: 0x00222BE7 File Offset: 0x00220DE7
		// (set) Token: 0x060055EA RID: 21994 RVA: 0x00222BEF File Offset: 0x00220DEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool UTF8
		{
			get
			{
				return this.Ooo_.O000oo0_.;
			}
			set
			{
				this.Ooo_.O000oo0_. = value;
			}
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x060055EB RID: 21995 RVA: 0x00222BF8 File Offset: 0x00220DF8
		// (set) Token: 0x060055EC RID: 21996 RVA: 0x00222C00 File Offset: 0x00220E00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Port
		{
			get
			{
				return this.O00Oo._0Oo0.;
			}
			set
			{
				this.O00Oo._0Oo0. = value;
			}
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x060055ED RID: 21997 RVA: 0x00222C09 File Offset: 0x00220E09
		// (set) Token: 0x060055EE RID: 21998 RVA: 0x00222C16 File Offset: 0x00220E16
		[o_00__("2701")]
		public FTPClient FTPClient
		{
			get
			{
				return this.O00Oo._0Oo0..FTPClient;
			}
			set
			{
				this.O00Oo._0Oo0..FTPClient = value;
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060055EF RID: 21999 RVA: 0x00222C24 File Offset: 0x00220E24
		// (set) Token: 0x060055F0 RID: 22000 RVA: 0x00222C31 File Offset: 0x00220E31
		public bool AutoUpdate
		{
			get
			{
				return this.O00Oo._0Oo0..AutoUpdate;
			}
			set
			{
				this.O00Oo._0Oo0..AutoUpdate = value;
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060055F1 RID: 22001 RVA: 0x00222C3F File Offset: 0x00220E3F
		// (set) Token: 0x060055F2 RID: 22002 RVA: 0x00222C47 File Offset: 0x00220E47
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string WebImage
		{
			get
			{
				return this.ImageFile;
			}
			set
			{
				this.ImageFile = value;
			}
		}

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x060055F3 RID: 22003 RVA: 0x00222C50 File Offset: 0x00220E50
		// (set) Token: 0x060055F4 RID: 22004 RVA: 0x00222C58 File Offset: 0x00220E58
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string FolderName
		{
			get
			{
				return this.o0o0o0o.0.;
			}
			set
			{
				this.o0o0o0o.0. = value;
			}
		}

		// Token: 0x04002221 RID: 8737
		private string <<EMPTY_NAME>>;

		// Token: 0x04002222 RID: 8738
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002223 RID: 8739
		private string <<EMPTY_NAME>>;

		// Token: 0x04002224 RID: 8740
		private string <<EMPTY_NAME>>;

		// Token: 0x04002225 RID: 8741
		private string <<EMPTY_NAME>>;

		// Token: 0x04002226 RID: 8742
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002227 RID: 8743
		private string <<EMPTY_NAME>>;

		// Token: 0x04002228 RID: 8744
		private CustomPictureBox <<EMPTY_NAME>>;

		// Token: 0x04002229 RID: 8745
		private int <<EMPTY_NAME>>;
	}
}
