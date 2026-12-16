using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000356 RID: 854
	[DesignerGenerated]
	internal partial class O\u3000\u3000\u3000\u3000\u3002 : Form
	{
		// Token: 0x06003537 RID: 13623 RVA: 0x0016FD20 File Offset: 0x0016DF20
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOO0o.Ooo. != null)
				{
					this.oOO0o.Ooo..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003538 RID: 13624 RVA: 0x0016FD60 File Offset: 0x0016DF60
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o00.o0o___0.(new C1Button());
			this.Oo0O_0ooo.O00.(new C1DockingTab());
			this.o.oo000o_o.(new C1DockingTabPage());
			this.Oo0O_0ooo.O00.(new PropertyGrid());
			this.Oo0O_0ooo.O00.(new C1DockingTabPage());
			this.Oo0O_0ooo.O00.(new SplitContainer());
			this.o.oo000o_o.(new PropertyGrid());
			this.Oo0O_0ooo.O00.(new RichTextBox());
			this.Oo0O_0ooo.O00.(new C1Button());
			this.o.ooO.(new C1Button());
			((ISupportInitialize)this.Oo.00.()).BeginInit();
			((ISupportInitialize)this.o._OO__OOO_oO.()).BeginInit();
			this.o._OO__OOO_oO.().SuspendLayout();
			this.Oo.00.().SuspendLayout();
			this.o._OO__OOO_oO.().SuspendLayout();
			((ISupportInitialize)this.oO._0.()).BeginInit();
			this.oO._0.().Panel1.SuspendLayout();
			this.oO._0.().Panel2.SuspendLayout();
			this.oO._0.().SuspendLayout();
			((ISupportInitialize)this.o._OO__OOO_oO.()).BeginInit();
			((ISupportInitialize)this.oO.oO.()).BeginInit();
			base.SuspendLayout();
			this.Oo.00.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.Oo.00.().Location = new Point(388, 526);
			this.Oo.00.().Name = "btnCancel";
			this.Oo.00.().Size = new Size(75, 23);
			this.Oo.00.().TabIndex = 2;
			this.Oo.00.().Text = "取消";
			this.Oo.00.().UseVisualStyleBackColor = true;
			this.o._OO__OOO_oO.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.o._OO__OOO_oO.().BorderStyle = BorderStyle.None;
			this.o._OO__OOO_oO.().Controls.Add(this.Oo.00.());
			this.o._OO__OOO_oO.().Controls.Add(this.o._OO__OOO_oO.());
			this.o._OO__OOO_oO.().Location = new Point(12, 12);
			this.o._OO__OOO_oO.().Name = "C1DockingTab1";
			this.o._OO__OOO_oO.().Size = new Size(451, 497);
			this.o._OO__OOO_oO.().TabIndex = 0;
			this.o._OO__OOO_oO.().TabsSpacing = 0;
			this.o._OO__OOO_oO.().TabStyle = TabStyleEnum.WindowsXP;
			this.o._OO__OOO_oO.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o._OO__OOO_oO.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.Oo.00.().Controls.Add(this.oO._0.());
			this.Oo.00.().Location = new Point(0, 25);
			this.Oo.00.().Name = "C1DockingTabPage1";
			this.Oo.00.().Size = new Size(451, 472);
			this.Oo.00.().TabIndex = 0;
			this.Oo.00.().Text = "属性";
			this.oO._0.().Dock = DockStyle.Fill;
			this.oO._0.().Location = new Point(0, 0);
			this.oO._0.().Name = "PropertyGrid1";
			this.oO._0.().Size = new Size(451, 472);
			this.oO._0.().TabIndex = 0;
			this.oO._0.().ToolbarVisible = false;
			this.o._OO__OOO_oO.().Controls.Add(this.oO._0.());
			this.o._OO__OOO_oO.().Location = new Point(0, 25);
			this.o._OO__OOO_oO.().Name = "C1DockingTabPage2";
			this.o._OO__OOO_oO.().Size = new Size(451, 472);
			this.o._OO__OOO_oO.().TabIndex = 1;
			this.o._OO__OOO_oO.().Text = "事件";
			this.oO._0.().Dock = DockStyle.Fill;
			this.oO._0.().Location = new Point(0, 0);
			this.oO._0.().Name = "SplitContainer1";
			this.oO._0.().Orientation = Orientation.Horizontal;
			this.oO._0.().Panel1.Controls.Add(this.o00.o0o___0.());
			this.oO._0.().Panel2.Controls.Add(this.oO._0.());
			this.oO._0.().Size = new Size(451, 472);
			this.oO._0.().SplitterDistance = 384;
			this.oO._0.().TabIndex = 0;
			this.o00.o0o___0.().Dock = DockStyle.Fill;
			this.o00.o0o___0.().Location = new Point(0, 0);
			this.o00.o0o___0.().Name = "PropertyGrid2";
			this.o00.o0o___0.().Size = new Size(451, 384);
			this.o00.o0o___0.().TabIndex = 0;
			this.o00.o0o___0.().ToolbarVisible = false;
			this.oO._0.().BorderStyle = BorderStyle.FixedSingle;
			this.oO._0.().Dock = DockStyle.Fill;
			this.oO._0.().Location = new Point(0, 0);
			this.oO._0.().Name = "txtCode";
			this.oO._0.().ReadOnly = true;
			this.oO._0.().Size = new Size(451, 84);
			this.oO._0.().TabIndex = 0;
			this.oO._0.().Text = "";
			this.oO._0.().WordWrap = false;
			this.o._OO__OOO_oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.o._OO__OOO_oO.().DialogResult = DialogResult.OK;
			this.o._OO__OOO_oO.().Location = new Point(297, 526);
			this.o._OO__OOO_oO.().Name = "btnOK";
			this.o._OO__OOO_oO.().Size = new Size(75, 23);
			this.o._OO__OOO_oO.().TabIndex = 1;
			this.o._OO__OOO_oO.().Text = "确定";
			this.o._OO__OOO_oO.().UseVisualStyleBackColor = true;
			this.oO.oO.().Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
			this.oO.oO.().Location = new Point(13, 526);
			this.oO.oO.().Name = "Button1";
			this.oO.oO.().Size = new Size(84, 23);
			this.oO.oO.().TabIndex = 3;
			this.oO.oO.().Text = "输出代码";
			this.oO.oO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(475, 561);
			base.Controls.Add(this.oO.oO.());
			base.Controls.Add(this.o._OO__OOO_oO.());
			base.Controls.Add(this.o._OO__OOO_oO.());
			base.Controls.Add(this.Oo.00.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0._._.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "表属性";
			((ISupportInitialize)this.Oo.00.()).EndInit();
			((ISupportInitialize)this.o._OO__OOO_oO.()).EndInit();
			this.o._OO__OOO_oO.().ResumeLayout(false);
			this.Oo.00.().ResumeLayout(false);
			this.o._OO__OOO_oO.().ResumeLayout(false);
			this.oO._0.().Panel1.ResumeLayout(false);
			this.oO._0.().Panel2.ResumeLayout(false);
			((ISupportInitialize)this.oO._0.()).EndInit();
			this.oO._0.().ResumeLayout(false);
			((ISupportInitialize)this.o._OO__OOO_oO.()).EndInit();
			((ISupportInitialize)this.oO.oO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06003539 RID: 13625 RVA: 0x0017048D File Offset: 0x0016E68D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0O_0ooo.O00.;
		}

		// Token: 0x0600353A RID: 13626 RVA: 0x00170498 File Offset: 0x0016E698
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo0O.0O_0.);
			C1Button oo0O_0ooo.O00. = this.Oo0O_0ooo.O00.;
			if (oo0O_0ooo.O00. != null)
			{
				oo0O_0ooo.O00..Click -= value;
			}
			this.Oo0O_0ooo.O00. = A_0;
			oo0O_0ooo.O00. = this.Oo0O_0ooo.O00.;
			if (oo0O_0ooo.O00. != null)
			{
				oo0O_0ooo.O00..Click += value;
			}
		}

		// Token: 0x0600353B RID: 13627 RVA: 0x001704DB File Offset: 0x0016E6DB
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.o_O_0O.o.;
		}

		// Token: 0x0600353C RID: 13628 RVA: 0x001704E3 File Offset: 0x0016E6E3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.o_O_0O.o. = A_0;
		}

		// Token: 0x0600353D RID: 13629 RVA: 0x001704EC File Offset: 0x0016E6EC
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_O_0O.o.;
		}

		// Token: 0x0600353E RID: 13630 RVA: 0x001704F4 File Offset: 0x0016E6F4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_O_0O.o. = A_0;
		}

		// Token: 0x0600353F RID: 13631 RVA: 0x001704FD File Offset: 0x0016E6FD
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.OO_00000.o_.;
		}

		// Token: 0x06003540 RID: 13632 RVA: 0x00170505 File Offset: 0x0016E705
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.OO_00000.o_. = A_0;
		}

		// Token: 0x06003541 RID: 13633 RVA: 0x0017050E File Offset: 0x0016E70E
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.o_O_0O.o.;
		}

		// Token: 0x06003542 RID: 13634 RVA: 0x00170518 File Offset: 0x0016E718
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.oO._0.);
			PropertyGrid propertyGrid = this.o_O_0O.o.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged -= value;
			}
			this.o_O_0O.o. = A_0;
			propertyGrid = this.o_O_0O.o.;
			if (propertyGrid != null)
			{
				propertyGrid.PropertyValueChanged += value;
			}
		}

		// Token: 0x06003543 RID: 13635 RVA: 0x0017055B File Offset: 0x0016E75B
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.o_O_0O.o.;
		}

		// Token: 0x06003544 RID: 13636 RVA: 0x00170563 File Offset: 0x0016E763
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.o_O_0O.o. = A_0;
		}

		// Token: 0x06003545 RID: 13637 RVA: 0x0017056C File Offset: 0x0016E76C
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.OO_00000.o_.;
		}

		// Token: 0x06003546 RID: 13638 RVA: 0x00170574 File Offset: 0x0016E774
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.o00.o0o___0.);
			SelectedGridItemChangedEventHandler value2 = new SelectedGridItemChangedEventHandler(this.oO._0.);
			PropertyGrid oo_00000.o_. = this.OO_00000.o_.;
			if (oo_00000.o_. != null)
			{
				oo_00000.o_..PropertyValueChanged -= value;
				oo_00000.o_..SelectedGridItemChanged -= value2;
			}
			this.OO_00000.o_. = A_0;
			oo_00000.o_. = this.OO_00000.o_.;
			if (oo_00000.o_. != null)
			{
				oo_00000.o_..PropertyValueChanged += value;
				oo_00000.o_..SelectedGridItemChanged += value2;
			}
		}

		// Token: 0x06003547 RID: 13639 RVA: 0x001705D2 File Offset: 0x0016E7D2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_00000.o_.;
		}

		// Token: 0x06003548 RID: 13640 RVA: 0x001705DC File Offset: 0x0016E7DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO00_.o00_o.);
			C1Button oo_00000.o_. = this.OO_00000.o_.;
			if (oo_00000.o_. != null)
			{
				oo_00000.o_..Click -= value;
			}
			this.OO_00000.o_. = A_0;
			oo_00000.o_. = this.OO_00000.o_.;
			if (oo_00000.o_. != null)
			{
				oo_00000.o_..Click += value;
			}
		}

		// Token: 0x06003549 RID: 13641 RVA: 0x0017061F File Offset: 0x0016E81F
		[CompilerGenerated]
		internal virtual RichTextBox <<EMPTY_NAME>>()
		{
			return this.o_O_0O.o.;
		}

		// Token: 0x0600354A RID: 13642 RVA: 0x00170627 File Offset: 0x0016E827
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RichTextBox A_0)
		{
			this.o_O_0O.o. = A_0;
		}

		// Token: 0x0600354B RID: 13643 RVA: 0x00170630 File Offset: 0x0016E830
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00.oo0O.;
		}

		// Token: 0x0600354C RID: 13644 RVA: 0x00170638 File Offset: 0x0016E838
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0oo__O.O.);
			C1Button c1Button = this.o00.oo0O.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o00.oo0O. = A_0;
			c1Button = this.o00.oo0O.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600354D RID: 13645 RVA: 0x0017067C File Offset: 0x0016E87C
		internal O\u3000\u3000\u3000\u3000\u3002(DataTable A_0)
		{
			base.Activated += this.oO.oO.;
			base.FormClosed += this.o._OO__OOO_oO.;
			base.FormClosing += this.o._OO__OOO_oO.;
			this.oOO0o.Ooo. = new List<string>();
			int num2;
			int num4;
			object obj;
			try
			{
				IL_47:
				int num = 1;
				this.oo.0_0O_0oO.();
				IL_4F:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_66:
				num = 3;
				Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
				{
					this.o._OO__OOO_oO.()
				});
				IL_86:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_8D:
				num = 5;
				this.oOO0o.Ooo. = A_0;
				IL_96:
				num = 6;
				this.oOO0o.Ooo. = A_0.frd_Setting;
				IL_A4:
				num = 7;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					A_0.BaseTable.TableName,
					""
				});
				IL_E1:
				num = 8;
				if (dataRow != null)
				{
					goto IL_1C6;
				}
				IL_E9:
				num = 9;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat(new string[]
				{
					"Select * From [",
					o0oO0O0_0__.O.__o__oOo.(),
					"]  Where [Table] = '",
					A_0.BaseTable.TableName,
					"' And [Column] = ''"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_131:
				num = 10;
				DataTable dataTable = new DataTable();
				IL_13B:
				num = 11;
				oleDbDataAdapter.Fill(dataTable);
				IL_148:
				num = 12;
				if (dataTable.Rows.Count <= 0)
				{
					goto IL_183;
				}
				IL_15A:
				num = 13;
				O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].ImportRow(dataTable.Rows[0]);
				IL_183:
				num = 14;
				dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					A_0.BaseTable.TableName,
					""
				});
				goto IL_24B;
				IL_1C6:
				num = 16;
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
				{
					"Select [Code] From [",
					o0oO0O0_0__.O.__o__oOo.(),
					"]  Where [Table] = '",
					A_0.BaseTable.TableName,
					"' And [Column] = ''"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_20E:
				num = 17;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_21B:
				num = 18;
				dataRow["Code"] = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_235:
				num = 19;
				dataRow.AcceptChanges();
				IL_23E:
				num = 20;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_24B:
				num = 21;
				if (dataRow == null)
				{
					goto IL_302;
				}
				IL_254:
				num = 22;
				PropertyInfo[] properties = this.oOO0o.Ooo..GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
				IL_26B:
				num = 23;
				foreach (PropertyInfo propertyInfo in properties)
				{
					IL_27E:
					num = 24;
					if (propertyInfo.GetSetMethod() != null && !oo0_0OO00O.O0oo.0.(propertyInfo))
					{
						IL_293:
						num = 25;
						if (oo0_0OO00O.o_O.o_OOo_O0o0.(propertyInfo) && !this.oOO0o.Ooo..Contains(propertyInfo.Name))
						{
							IL_2B3:
							num = 26;
							propertyInfo.SetValue(A_0.frd_Setting, null, null);
						}
					}
					IL_2C5:
					num = 27;
				}
				IL_2D6:
				num = 28;
				string a_ = DataTable.o_o.0O_0OoOO__.(Conversions.ToString(dataRow["Code"]));
				IL_2F0:
				num = 29;
				O__OO0__O.oO_OO0.OOoOO.(this.oOO0o.Ooo., a_, '\v');
				IL_302:
				num = 30;
				this.oOO0o.Ooo. = O__OO0__O.O.__.(this.oOO0o.Ooo., false, '\v', true);
				IL_31A:
				num = 31;
				this.o_0_0O0o._OOo. = O__OO0__O.O.__.(this.oOO0o.Ooo., true, '\v', true);
				IL_332:
				num = 32;
				this.oO._0.().SelectedObject = new Oo0000O_oO0(this.oOO0o.Ooo., new string[0], true, false);
				IL_353:
				num = 33;
				this.o00.o0o___0.().SelectedObject = new Oo0000O_oO0(this.oOO0o.Ooo., new string[0], false, true);
				IL_374:
				num = 34;
				this.Text = this.Text + " - " + A_0.Name;
				IL_393:
				num = 35;
				this.oOO0o.Ooo. = A_0.MultiRowHeader;
				IL_3A2:
				goto IL_484;
				IL_3A7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_445:
				goto IL_479;
				IL_447:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_457:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_447;
			}
			IL_479:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_484:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600354E RID: 13646 RVA: 0x00170B34 File Offset: 0x0016ED34
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o00.o0o___0.();
		}

		// Token: 0x0600354F RID: 13647 RVA: 0x00170B3C File Offset: 0x0016ED3C
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator<Table> enumerator = OO_00oOO.Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Table table = enumerator.Current;
					IL_20:
					num2 = 3;
					table.o0o_0_0o.0.(table.View.oo0O.oo_O0__O.());
					IL_35:
					num2 = 4;
				}
				IL_40:
				num2 = 5;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_4D:
				num2 = 6;
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
				{
					"Select [Code] From [",
					o0oO0O0_0__.O.__o__oOo.(),
					"]  Where [Table] = '",
					this.oOO0o.Ooo..BaseTable.TableName,
					"' And [Column] = ''"
				}), O00O0_oo_.O_._0o_Oo0.());
				IL_99:
				num2 = 7;
				O00O0_oo_.O_._0o_Oo0.().Open();
				IL_A5:
				num2 = 8;
				object obj = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				IL_B4:
				num2 = 9;
				if (obj == null)
				{
					goto IL_179;
				}
				IL_BD:
				num2 = 10;
				DataTableProperty dataTableProperty = new DataTableProperty();
				IL_C7:
				num2 = 11;
				obj = DataTable.o_o.0O_0OoOO__.(obj.ToString());
				IL_D6:
				num2 = 12;
				O__OO0__O.oO_OO0.OOoOO.(dataTableProperty, obj.ToString(), '\v');
				IL_E8:
				num2 = 13;
				PropertyInfo[] properties = dataTableProperty.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
				IL_FB:
				num2 = 14;
				foreach (PropertyInfo propertyInfo in properties)
				{
					IL_10E:
					num2 = 15;
					if (propertyInfo.GetSetMethod() != null && !oo0_0OO00O.O0oo.0.(propertyInfo))
					{
						IL_123:
						num2 = 16;
						if (oo0_0OO00O.o_O.o_OOo_O0o0.(propertyInfo) && !this.oOO0o.Ooo..Contains(propertyInfo.Name))
						{
							IL_143:
							num2 = 17;
							propertyInfo.SetValue(this.oOO0o.Ooo..frd_Setting, RuntimeHelpers.GetObjectValue(propertyInfo.GetValue(dataTableProperty, null)), null);
						}
					}
					IL_168:
					num2 = 18;
				}
				IL_179:
				num2 = 19;
				O00O0_oo_.O_._0o_Oo0.().Close();
				IL_186:
				num2 = 20;
				this.oOO0o.Ooo..o0O_oO0._.(true);
				IL_195:
				num2 = 21;
				this.oOO0o.Ooo..o0o0.o.(true);
				IL_1A4:
				num2 = 22;
				IEnumerator<DataTable> enumerator2 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					DataTable dataTable = enumerator2.Current;
					IL_1BE:
					num2 = 23;
					dataTable.O.O_o0_0_.();
					IL_1C9:
					num2 = 24;
				}
				IL_1D5:
				num2 = 25;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_1E3:
				num2 = 26;
				IEnumerator<Table> enumerator3 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Table table2 = enumerator3.Current;
					IL_1FD:
					num2 = 27;
					if (table2.View.oo_Oo_Oo._oo.().TableName == this.oOO0o.Ooo..Name)
					{
						IL_21E:
						num2 = 28;
						table2.foxGrid.Invalidate();
					}
					IL_22D:
					num2 = 29;
				}
				IL_239:
				num2 = 30;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_247:
				num2 = 31;
				IEnumerator<Table> enumerator4 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					Table table3 = enumerator4.Current;
					IL_264:
					num2 = 32;
					if (table3.DataTable == this.oOO0o.Ooo.)
					{
						IL_276:
						num2 = 33;
						table3.AllowBackEndFilter = this.oOO0o.Ooo..AllowBackEndFilter;
						IL_28B:
						num2 = 34;
						if (this.oOO0o.Ooo. != this.oOO0o.Ooo..MultiRowHeader)
						{
							IL_2A1:
							num2 = 35;
							table3.BuildHeader();
						}
						IL_2AB:
						num2 = 36;
						TableEventArgs tableEventArgs = new TableEventArgs(table3);
						IL_2B7:
						num2 = 37;
						O00O0_oo_.OOoo0_00.O0o_O.(this.oOO0o.Ooo..O.O00_O., "AfterLoadTableSetting", new object[]
						{
							tableEventArgs
						}, true, table3.DataTable.Name, false);
					}
					IL_2E9:
					num2 = 38;
				}
				IL_2F8:
				num2 = 39;
				if (enumerator4 != null)
				{
					enumerator4.Dispose();
				}
				IL_306:
				num2 = 40;
				if (!O00O0_oo_.O__o00o0.Ooo..ShowTableIcon)
				{
					goto IL_378;
				}
				IL_315:
				num2 = 41;
				IEnumerator enumerator5 = Main.O0.oOO00..oO00_.O.().TabPages.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj2 = enumerator5.Current;
					ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj2;
					IL_33E:
					num2 = 42;
					ooOOoOoOo_O.Image = ooOOoOoOo_O.O.o0ooo_0_oo_.()._frdIcon;
					IL_354:
					num2 = 43;
				}
				IL_360:
				num2 = 44;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_378:
				num2 = 45;
				this.OO_00000.o_. = false;
				IL_382:
				num2 = 46;
				this.O.OO___. = false;
				IL_38C:
				goto IL_49A;
				IL_391:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_45B:
				goto IL_48F;
				IL_45D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_46D:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_45D;
			}
			IL_48F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_49A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003550 RID: 13648 RVA: 0x00171008 File Offset: 0x0016F208
		private void <<EMPTY_NAME>>()
		{
			O__OO0__O.oO_OO0.OOoOO.(this.oOO0o.Ooo., this.oOO0o.Ooo., '\v');
			O__OO0__O.oO_OO0.OOoOO.(this.oOO0o.Ooo., this.o_0_0O0o._OOo., '\v');
			this.OO_00000.o_. = false;
			this.O.OO___. = false;
			this.oOO0o.Ooo..o0o0.o.(false);
		}

		// Token: 0x06003551 RID: 13649 RVA: 0x00171058 File Offset: 0x0016F258
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			this.oO._0.(RuntimeHelpers.GetObjectValue(A_0), new SelectedGridItemChangedEventArgs(null, this.o00.o0o___0.().SelectedGridItem));
			this.O.OO___. = true;
			if (!this.oOO0o.Ooo..Contains(A_1.ChangedItem.PropertyDescriptor.Name))
			{
				this.oOO0o.Ooo..Add(A_1.ChangedItem.PropertyDescriptor.Name);
			}
		}

		// Token: 0x06003552 RID: 13650 RVA: 0x001710C4 File Offset: 0x0016F2C4
		private void <<EMPTY_NAME>>(object A_0, SelectedGridItemChangedEventArgs A_1)
		{
			if (A_1.NewSelection == null || A_1.NewSelection.Value == null)
			{
				this.oO._0.().Text = "";
				return;
			}
			EventString eventString = (EventString)A_1.NewSelection.Value;
			if (eventString.Count > 0)
			{
				this.oO._0.().Text = eventString[0];
				return;
			}
			this.oO._0.().Text = "";
		}

		// Token: 0x06003553 RID: 13651 RVA: 0x00171134 File Offset: 0x0016F334
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.Refresh();
		}

		// Token: 0x06003554 RID: 13652 RVA: 0x0017113C File Offset: 0x0016F33C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.O.OO___. || MessageBox.Show("确定要取消修改吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
			{
				this.o0oo__O.O.();
				base.DialogResult = DialogResult.Cancel;
			}
		}

		// Token: 0x06003555 RID: 13653 RVA: 0x00171168 File Offset: 0x0016F368
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Developer", true) == 0 && OO_00oOO.User.Type != UserTypeEnum.Developer)
			{
				if (A_1.OldValue == null)
				{
					((DataTableProperty)((Oo0000O_oO0)this.oO._0.().SelectedObject).oOo0.0_O_oo_.()).Developer = "";
				}
				else
				{
					((DataTableProperty)((Oo0000O_oO0)this.oO._0.().SelectedObject).oOo0.0_O_oo_.()).Developer = A_1.OldValue.ToString();
				}
				MessageBox.Show("非开发者不能更改设计者属性!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.OO_00000.o_. = true;
		}

		// Token: 0x06003556 RID: 13654 RVA: 0x00171214 File Offset: 0x0016F414
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				"AssemblyVertion",
				oooOo.O_0_.o__o_o_.
			});
			if (dataRow == null)
			{
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
				dataRow = dataTable.NewRow();
				dataRow["Name"] = "AssemblyVertion";
				dataRow["Type"] = oooOo.O_0_.o__o_o_.;
				dataRow["Config"] = 0;
				dataTable.Rows.Add(dataRow);
			}
			int num;
			int.TryParse(dataRow["Config"].ToString(), out num);
			num++;
			dataRow["Config"] = num;
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
			if (num >= 40 && num % 5 == 0)
			{
				SQLCommand sqlcommand = new SQLCommand();
				if (!ShareLibriay.PropertyIsReady())
				{
					sqlcommand.CommandText = string.Concat(new string[]
					{
						"Insert Into [",
						o0oO0O0_0__.OoOoooO.oooO0o.(),
						"] ([Name],[Type],[DataSource]) Values('',",
						Conversions.ToString(0),
						",'",
						this.oOO0o.Ooo..Name,
						"')"
					});
					try
					{
						sqlcommand.ExecuteNonQuery();
					}
					catch (Exception ex)
					{
					}
				}
			}
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06003557 RID: 13655 RVA: 0x0017139C File Offset: 0x0016F59C
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (this.OO_00000.o_. | this.O.OO___.)
			{
				DialogResult dialogResult = MessageBox.Show("保存修改吗?", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				if (dialogResult == DialogResult.Cancel)
				{
					A_1.Cancel = true;
					return;
				}
				if (dialogResult == DialogResult.Yes)
				{
					this.o00.o0o___0.();
					return;
				}
				this.o0oo__O.O.();
			}
		}

		// Token: 0x06003558 RID: 13656 RVA: 0x001713E8 File Offset: 0x0016F5E8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OO_00oOO.o__.OO0o.(OO_00oOO.OOO0O__OOO.o0oo_._., this.oOO0o.Ooo..Name);
		}

		// Token: 0x04001567 RID: 5479
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001568 RID: 5480
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001569 RID: 5481
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x0400156A RID: 5482
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400156B RID: 5483
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x0400156C RID: 5484
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400156D RID: 5485
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x0400156E RID: 5486
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x0400156F RID: 5487
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001570 RID: 5488
		[CompilerGenerated]
		private RichTextBox <<EMPTY_NAME>>;

		// Token: 0x04001571 RID: 5489
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001572 RID: 5490
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04001573 RID: 5491
		private DataTableProperty <<EMPTY_NAME>>;

		// Token: 0x04001574 RID: 5492
		private string <<EMPTY_NAME>>;

		// Token: 0x04001575 RID: 5493
		private string <<EMPTY_NAME>>;

		// Token: 0x04001576 RID: 5494
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001577 RID: 5495
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001578 RID: 5496
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001579 RID: 5497
		private List<string> <<EMPTY_NAME>>;
	}
}
