using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 图片框
	/// </summary>
	// Token: 0x02000532 RID: 1330
	[ComVisible(true)]
	public class PictureBox : Control, O_OooOo0_
	{
		// Token: 0x060058B9 RID: 22713 RVA: 0x0025F739 File Offset: 0x0025D939
		internal PictureBox(CustomPictureBox A_0) : base(A_0, ControlTypeEnum.PictureBox)
		{
			this.O00Oo._0Oo0. = 21;
			this.O00Oo._0Oo0. = A_0;
			this.O00Oo._0Oo0..AutoScroll = true;
			this.O00Oo._0Oo0..PictureBox1.Enabled = true;
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x170014A2 RID: 5282
		// (get) Token: 0x060058BA RID: 22714 RVA: 0x0025F770 File Offset: 0x0025D970
		// (set) Token: 0x060058BB RID: 22715 RVA: 0x0025F778 File Offset: 0x0025D978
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

		/// <summary>
		/// 图片
		/// </summary>
		// Token: 0x170014A3 RID: 5283
		// (get) Token: 0x060058BC RID: 22716 RVA: 0x0025F84A File Offset: 0x0025DA4A
		// (set) Token: 0x060058BD RID: 22717 RVA: 0x0025F857 File Offset: 0x0025DA57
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

		/// <summary>
		/// 图片缩放模式
		/// </summary>
		// Token: 0x170014A4 RID: 5284
		// (get) Token: 0x060058BE RID: 22718 RVA: 0x0025F865 File Offset: 0x0025DA65
		// (set) Token: 0x060058BF RID: 22719 RVA: 0x0025F872 File Offset: 0x0025DA72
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

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x170014A5 RID: 5285
		// (get) Token: 0x060058C0 RID: 22720 RVA: 0x0025F880 File Offset: 0x0025DA80
		// (set) Token: 0x060058C1 RID: 22721 RVA: 0x0025F88D File Offset: 0x0025DA8D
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

		/// <summary>
		/// 是否自动出现滚动条
		/// </summary>
		// Token: 0x170014A6 RID: 5286
		// (get) Token: 0x060058C2 RID: 22722 RVA: 0x0025F89B File Offset: 0x0025DA9B
		// (set) Token: 0x060058C3 RID: 22723 RVA: 0x0025F8A8 File Offset: 0x0025DAA8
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

		/// <summary>
		/// 设置要显示的图片文件
		/// </summary>
		// Token: 0x170014A7 RID: 5287
		// (get) Token: 0x060058C4 RID: 22724 RVA: 0x0025F8B6 File Offset: 0x0025DAB6
		// (set) Token: 0x060058C5 RID: 22725 RVA: 0x0025F8C3 File Offset: 0x0025DAC3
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

		/// <summary>
		/// 增加控件
		/// </summary>
		/// <param name="Control">要增加的控件</param>
		// Token: 0x060058C6 RID: 22726 RVA: 0x0025F8D4 File Offset: 0x0025DAD4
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

		/// <summary>
		/// 删除指定名称的控件
		/// </summary>
		/// <param name="Name">要被删除的控件的名称</param>
		// Token: 0x060058C7 RID: 22727 RVA: 0x0025F93C File Offset: 0x0025DB3C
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

		/// <summary>
		/// 删除所有控件
		/// </summary>
		// Token: 0x060058C8 RID: 22728 RVA: 0x0025F9D4 File Offset: 0x0025DBD4
		public void ClearControl()
		{
			for (int i = this.O00Oo._0Oo0..PictureBox1.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.O00Oo._0Oo0..PictureBox1.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.O00Oo._0Oo0..PictureBox1.Controls, a_);
			}
			O_0_OoOoO.OO0.Oo.(this.O00Oo._0Oo0..PictureBox1);
		}

		/// <summary>
		/// 返回一个集合，包括所有顶层子控件
		/// </summary>
		// Token: 0x170014A8 RID: 5288
		// (get) Token: 0x060058C9 RID: 22729 RVA: 0x0025FA40 File Offset: 0x0025DC40
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.O00Oo._0Oo0..PictureBox1);
			}
		}

		// Token: 0x060058CA RID: 22730 RVA: 0x0025FA52 File Offset: 0x0025DC52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x170014A9 RID: 5289
		// (get) Token: 0x060058CB RID: 22731 RVA: 0x0025FA5B File Offset: 0x0025DC5B
		// (set) Token: 0x060058CC RID: 22732 RVA: 0x0025FA63 File Offset: 0x0025DC63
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

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x060058CD RID: 22733 RVA: 0x0025FA6C File Offset: 0x0025DC6C
		// (set) Token: 0x060058CE RID: 22734 RVA: 0x0025FA74 File Offset: 0x0025DC74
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

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060058CF RID: 22735 RVA: 0x0025FA7D File Offset: 0x0025DC7D
		// (set) Token: 0x060058D0 RID: 22736 RVA: 0x0025FA85 File Offset: 0x0025DC85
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

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060058D1 RID: 22737 RVA: 0x0025FA8E File Offset: 0x0025DC8E
		// (set) Token: 0x060058D2 RID: 22738 RVA: 0x0025FA96 File Offset: 0x0025DC96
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

		// Token: 0x170014AD RID: 5293
		// (get) Token: 0x060058D3 RID: 22739 RVA: 0x0025FA9F File Offset: 0x0025DC9F
		// (set) Token: 0x060058D4 RID: 22740 RVA: 0x0025FAA7 File Offset: 0x0025DCA7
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

		// Token: 0x170014AE RID: 5294
		// (get) Token: 0x060058D5 RID: 22741 RVA: 0x0025FAB0 File Offset: 0x0025DCB0
		// (set) Token: 0x060058D6 RID: 22742 RVA: 0x0025FAB8 File Offset: 0x0025DCB8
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

		/// <summary>
		/// 用于设置远程FTPClient
		/// </summary>
		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x060058D7 RID: 22743 RVA: 0x0025FAC1 File Offset: 0x0025DCC1
		// (set) Token: 0x060058D8 RID: 22744 RVA: 0x0025FACE File Offset: 0x0025DCCE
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

		/// <summary>
		/// 是否自动更新图片
		/// </summary>
		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x060058D9 RID: 22745 RVA: 0x0025FADC File Offset: 0x0025DCDC
		// (set) Token: 0x060058DA RID: 22746 RVA: 0x0025FAE9 File Offset: 0x0025DCE9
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

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x060058DB RID: 22747 RVA: 0x0025FAF7 File Offset: 0x0025DCF7
		// (set) Token: 0x060058DC RID: 22748 RVA: 0x0025FAFF File Offset: 0x0025DCFF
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

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x060058DD RID: 22749 RVA: 0x0025FB08 File Offset: 0x0025DD08
		// (set) Token: 0x060058DE RID: 22750 RVA: 0x0025FB10 File Offset: 0x0025DD10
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

		// Token: 0x04002313 RID: 8979
		private string <<EMPTY_NAME>>;

		// Token: 0x04002314 RID: 8980
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002315 RID: 8981
		private string <<EMPTY_NAME>>;

		// Token: 0x04002316 RID: 8982
		private string <<EMPTY_NAME>>;

		// Token: 0x04002317 RID: 8983
		private string <<EMPTY_NAME>>;

		// Token: 0x04002318 RID: 8984
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002319 RID: 8985
		private string <<EMPTY_NAME>>;

		// Token: 0x0400231A RID: 8986
		private CustomPictureBox <<EMPTY_NAME>>;

		// Token: 0x0400231B RID: 8987
		private int <<EMPTY_NAME>>;
	}
}
