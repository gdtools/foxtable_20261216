using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000382 RID: 898
	[DesignerGenerated]
	internal partial class gg : Form
	{
		// Token: 0x06003A18 RID: 14872 RVA: 0x001A0368 File Offset: 0x0019E568
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_oo000o_0o._. != null)
				{
					this.o_oo000o_0o._..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003A19 RID: 14873 RVA: 0x001A03A8 File Offset: 0x0019E5A8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(gg));
			this.o_oo000o_0o._.(new C1FlexGrid());
			this.o_oo000o_0o._.(new C1Button());
			this.O_0_o.0O0o000o.(new C1Button());
			this.o.o_oo.(new C1Button());
			((ISupportInitialize)this.o0.__.()).BeginInit();
			base.SuspendLayout();
			this.o0.__.().AllowDelete = true;
			this.o0.__.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.o0.__.().ExtendLastCol = true;
			this.o0.__.().Location = new Point(13, 12);
			this.o0.__.().Name = "C1FlexGrid1";
			this.o0.__.().Rows.Count = 1;
			this.o0.__.().Rows.DefaultSize = 20;
			this.o0.__.().Size = new Size(380, 215);
			this.o0.__.().TabIndex = 0;
			this.o0.__.().DialogResult = DialogResult.OK;
			this.o0.__.().Location = new Point(237, 242);
			this.o0.__.().Name = "btnOK";
			this.o0.__.().Size = new Size(75, 23);
			this.o0.__.().TabIndex = 1;
			this.o0.__.().Text = "确定";
			this.o0.__.().UseVisualStyleBackColor = true;
			this.O_0_o.0O0o000o.().DialogResult = DialogResult.Cancel;
			this.O_0_o.0O0o000o.().Location = new Point(318, 242);
			this.O_0_o.0O0o000o.().Name = "btnCancel";
			this.O_0_o.0O0o000o.().Size = new Size(75, 23);
			this.O_0_o.0O0o000o.().TabIndex = 2;
			this.O_0_o.0O0o000o.().Text = "取消";
			this.O_0_o.0O0o000o.().UseVisualStyleBackColor = true;
			this.oo0.o_0.().Location = new Point(13, 242);
			this.oo0.o_0.().Name = "btnDel";
			this.oo0.o_0.().Size = new Size(75, 23);
			this.oo0.o_0.().TabIndex = 4;
			this.oo0.o_0.().Text = "删除";
			this.oo0.o_0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(404, 277);
			base.Controls.Add(this.oo0.o_0.());
			base.Controls.Add(this.O_0_o.0O0o000o.());
			base.Controls.Add(this.o0.__.());
			base.Controls.Add(this.o0.__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oOO0.0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "全局变量";
			((ISupportInitialize)this.o0.__.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06003A1A RID: 14874 RVA: 0x001A06AB File Offset: 0x0019E8AB
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o_oo000o_0o._.;
		}

		// Token: 0x06003A1B RID: 14875 RVA: 0x001A06B3 File Offset: 0x0019E8B3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			this.o_oo000o_0o._. = A_0;
		}

		// Token: 0x06003A1C RID: 14876 RVA: 0x001A06BC File Offset: 0x0019E8BC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_oo000o_0o._.;
		}

		// Token: 0x06003A1D RID: 14877 RVA: 0x001A06C4 File Offset: 0x0019E8C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0.o_0.);
			C1Button c1Button = this.o_oo000o_0o._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_oo000o_0o._. = A_0;
			c1Button = this.o_oo000o_0o._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A1E RID: 14878 RVA: 0x001A0707 File Offset: 0x0019E907
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o_oo.;
		}

		// Token: 0x06003A1F RID: 14879 RVA: 0x001A070F File Offset: 0x0019E90F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.o_oo. = A_0;
		}

		// Token: 0x06003A20 RID: 14880 RVA: 0x001A0718 File Offset: 0x0019E918
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O_O0._Oooo_.;
		}

		// Token: 0x06003A21 RID: 14881 RVA: 0x001A0720 File Offset: 0x0019E920
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_oO_.o_0_O.);
			C1Button c1Button = this.o_O_O0._Oooo_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_O_O0._Oooo_. = A_0;
			c1Button = this.o_O_O0._Oooo_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x001A0764 File Offset: 0x0019E964
		public gg()
		{
			base.Load += this.O_0_o.0O0o000o.;
			base.FormClosed += this.o0.__.;
			this.o0.__.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			C1FlexGrid c1FlexGrid = this.o0.__.();
			c1FlexGrid.Styles.SelectedColumnHeader.Clear();
			c1FlexGrid.Styles.Alternate.Clear();
			c1FlexGrid.Styles.Focus.Clear();
			c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
			c1FlexGrid.FocusRect = FocusRectEnum.Solid;
			c1FlexGrid.AllowSorting = AllowSortingEnum.None;
		}

		// Token: 0x06003A23 RID: 14883 RVA: 0x001A0818 File Offset: 0x0019EA18
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				this.o_oo000o_0o._. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"Variables",
					oooOo.OooO0O_OO_O.o.
				});
				IL_45:
				num2 = 3;
				if (this.o_oo000o_0o._. != null)
				{
					goto IL_C6;
				}
				IL_4F:
				num2 = 4;
				this.o_oo000o_0o._. = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
				IL_70:
				num2 = 5;
				this.o_oo000o_0o._.["Name"] = "Variables";
				IL_87:
				num2 = 6;
				this.o_oo000o_0o._.["Type"] = oooOo.OooO0O_OO_O.o.;
				IL_A0:
				num2 = 7;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(this.o_oo000o_0o._.);
				IL_C6:
				num2 = 8;
				if (this.o_oo000o_0o._..IsNull("Config"))
				{
					goto IL_147;
				}
				IL_DA:
				num2 = 9;
				string[] array = Conversions.ToString(this.o_oo000o_0o._.["Config"]).Split(new char[]
				{
					'\r',
					'\n'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_109:
				num2 = 10;
				foreach (string str in array)
				{
					IL_11B:
					num2 = 11;
					this.o0.__.().AddItem("\t" + str);
					IL_136:
					num2 = 12;
				}
				IL_147:
				num2 = 13;
				this.o0.__.().AllowAddNew = true;
				IL_156:
				goto IL_1E0;
				IL_15B:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1A1:
				goto IL_1D5;
				IL_1A3:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1B3:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1A3;
			}
			IL_1D5:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1E0:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003A24 RID: 14884 RVA: 0x001A0A2C File Offset: 0x0019EC2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.o0.__.();
			if (c1FlexGrid.Rows.Count > 2)
			{
				this.o_oo000o_0o._.["Config"] = c1FlexGrid.GetCellRange(1, 1, c1FlexGrid.Rows.Count - 2, 3).Clip;
			}
			else
			{
				this.o_oo000o_0o._.["Config"] = "";
			}
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
			OO_00oOO.Vars.Clear();
			O0_0_O__.oO_0.o0o0o.();
		}

		// Token: 0x06003A25 RID: 14885 RVA: 0x001A0AC0 File Offset: 0x0019ECC0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o0.__.().Row >= 1 && this.o0.__.().Row < this.o0.__.().Rows.Count - 1)
			{
				this.o0.__.().Rows.Remove(this.o0.__.().Row);
			}
			this.o0.__.().Focus();
		}

		// Token: 0x06003A26 RID: 14886 RVA: 0x001A0B22 File Offset: 0x0019ED22
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017CE RID: 6094
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017CF RID: 6095
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040017D0 RID: 6096
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D1 RID: 6097
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D2 RID: 6098
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017D3 RID: 6099
		private DataRow <<EMPTY_NAME>>;
	}
}
