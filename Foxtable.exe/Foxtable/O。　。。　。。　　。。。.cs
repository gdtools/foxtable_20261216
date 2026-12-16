using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x0200036C RID: 876
	[DesignerGenerated]
	internal partial class O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x0600379A RID: 14234 RVA: 0x0018B30C File Offset: 0x0018950C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.o0OOoOo_.o0_0_. != null)
			{
				this.o0OOoOo_.o0_0_..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x0600379B RID: 14235 RVA: 0x0018B32C File Offset: 0x0018952C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooo__.O_0.(new Label());
			this.OoO_.Oo.(new C1TextBox());
			this.OoO_.Oo.(new Label());
			this.oOo.o.(new C1TextBox());
			this.O._o_o0.(new C1Button());
			this.O_.__0OOo.(new Label());
			this.OO.oO0_OooO.(new C1Button());
			this.oO._0o0_o.(new C1Button());
			this.o__Oo.Oo_0o_0.(new FolderBrowserDialog());
			this.o__Oo.Oo_0o_0.(new C1CheckBox());
			this.ooo__.O_0.(new C1DockingTab());
			this.O__.0o0o.(new C1DockingTabPage());
			this.ooo__.O_0.(new C1DockingTabPage());
			this.o._o_0__O_.(new C1Button());
			this.Oo._Oo.(new C1Button());
			this.oO_o_._0O.(new C1Button());
			this.oOoO_oo._o000.(new C1Button());
			this.O___o0o.o.(new C1Button());
			this.Oo_O0O.0o.(new C1Button());
			this.OoO_.Oo.(new C1DockingTab());
			this.o__Oo.Oo_0o_0.(new C1DockingTabPage());
			this.O_.__0OOo.(new O_Oo());
			this.o__.oOO0.(new C1DockingTabPage());
			this.OoO_.Oo.(new O_Oo());
			this.oo0O0O_O0.o.(new C1DockingTabPage());
			this.oOo.o.(new O_Oo());
			((ISupportInitialize)this.oo_o0o00o0o.oo.()).BeginInit();
			this.oo_o0o00o0o.oo.().SuspendLayout();
			this.o_.O0o___.().SuspendLayout();
			this.oo_o0o00o0o.oo.().SuspendLayout();
			((ISupportInitialize)this.o_._O_O_0o0.()).BeginInit();
			this.o_._O_O_0o0.().SuspendLayout();
			this.OooO._Oo00oo__.().SuspendLayout();
			this.OOOOo._O0.().SuspendLayout();
			this.o0OO0o0o.o0.().SuspendLayout();
			base.SuspendLayout();
			this.oo_O.00oo0__.().AutoSize = true;
			this.oo_O.00oo0__.().Location = new Point(23, 22);
			this.oo_O.00oo0__.().Name = "Label1";
			this.oo_O.00oo0__.().Size = new Size(59, 12);
			this.oo_O.00oo0__.().TabIndex = 0;
			this.oo_O.00oo0__.().Text = "项目名称:";
			this.o_._O_O_0o0.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.o_._O_O_0o0.().Location = new Point(23, 37);
			this.o_._O_O_0o0.().Name = "txtName";
			this.o_._O_O_0o0.().Size = new Size(487, 21);
			this.o_._O_O_0o0.().TabIndex = 1;
			this.o_._O_O_0o0.().AutoSize = true;
			this.o_._O_O_0o0.().Location = new Point(23, 71);
			this.o_._O_O_0o0.().Name = "Label2";
			this.o_._O_O_0o0.().Size = new Size(59, 12);
			this.o_._O_O_0o0.().TabIndex = 2;
			this.o_._O_O_0o0.().Text = "项目位置:";
			this.oo_O.00oo0__.().Anchor = (AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right);
			this.oo_O.00oo0__.().Location = new Point(23, 86);
			this.oo_O.00oo0__.().Name = "txtFolder";
			this.oo_O.00oo0__.().ReadOnly = true;
			this.oo_O.00oo0__.().Size = new Size(487, 21);
			this.oo_O.00oo0__.().TabIndex = 3;
			this.OoOo_0.0.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.OoOo_0.0.().Location = new Point(516, 84);
			this.OoOo_0.0.().Name = "btnFolderBrowser";
			this.OoOo_0.0.().Size = new Size(65, 23);
			this.OoOo_0.0.().TabIndex = 4;
			this.OoOo_0.0.().Text = "浏览(B)";
			this.OoOo_0.0.().UseVisualStyleBackColor = true;
			this.O_oo0o_._0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.O_oo0o_._0.().Location = new Point(23, 168);
			this.O_oo0o_._0.().Name = "lblDescription";
			this.O_oo0o_._0.().Size = new Size(558, 193);
			this.O_oo0o_._0.().TabIndex = 5;
			this.O_oo0o_._0.().Text = "提示:";
			this.O.o_OoO_o.().Anchor = AnchorStyles.Bottom;
			this.O.o_OoO_o.().Location = new Point(238, 442);
			this.O.o_OoO_o.().Name = "btnOK";
			this.O.o_OoO_o.().Size = new Size(75, 23);
			this.O.o_OoO_o.().TabIndex = 1;
			this.O.o_OoO_o.().Text = "确定(&O)";
			this.O.o_OoO_o.().UseVisualStyleBackColor = true;
			this.O._0_0oOO0.().Anchor = AnchorStyles.Bottom;
			this.O._0_0oOO0.().DialogResult = DialogResult.Cancel;
			this.O._0_0oOO0.().Location = new Point(319, 442);
			this.O._0_0oOO0.().Name = "btnCancel";
			this.O._0_0oOO0.().Size = new Size(75, 23);
			this.O._0_0oOO0.().TabIndex = 2;
			this.O._0_0oOO0.().Text = "取消(&X)";
			this.O._0_0oOO0.().UseVisualStyleBackColor = true;
			this.oo_o0o00o0o.oo.().Description = "系统位置";
			this.oo_o0o00o0o.oo.().AutoCheck = false;
			this.oo_o0o00o0o.oo.().AutoSize = true;
			this.oo_o0o00o0o.oo.().Checked = true;
			this.oo_o0o00o0o.oo.().CheckState = CheckState.Checked;
			this.oo_o0o00o0o.oo.().Location = new Point(23, 124);
			this.oo_o0o00o0o.oo.().Name = "chkCreateFolder";
			this.oo_o0o00o0o.oo.().Size = new Size(108, 16);
			this.oo_o0o00o0o.oo.().TabIndex = 8;
			this.oo_o0o00o0o.oo.().Text = "创建专用文件夹";
			this.oo_o0o00o0o.oo.().UseVisualStyleBackColor = true;
			this.oo_o0o00o0o.oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_.O0o___.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oo_o0o00o0o.oo.());
			this.oo_o0o00o0o.oo.().Location = new Point(12, 12);
			this.oo_o0o00o0o.oo.().Name = "C1DockingTab1";
			this.oo_o0o00o0o.oo.().Size = new Size(609, 413);
			this.oo_o0o00o0o.oo.().TabIndex = 0;
			this.oo_o0o00o0o.oo.().TabsCanFocus = false;
			this.oo_o0o00o0o.oo.().TabsSpacing = 0;
			this.oo_o0o00o0o.oo.().TabStyle = TabStyleEnum.WindowsXP;
			this.oo_o0o00o0o.oo.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.oo_o0o00o0o.oo.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o_.O0o___.().Controls.Add(this.oo_O.00oo0__.());
			this.o_.O0o___.().Controls.Add(this.o_._O_O_0o0.());
			this.o_.O0o___.().Controls.Add(this.oo_o0o00o0o.oo.());
			this.o_.O0o___.().Controls.Add(this.oo_O.00oo0__.());
			this.o_.O0o___.().Controls.Add(this.OoOo_0.0.());
			this.o_.O0o___.().Controls.Add(this.o_._O_O_0o0.());
			this.o_.O0o___.().Controls.Add(this.O_oo0o_._0.());
			this.o_.O0o___.().Location = new Point(2, 26);
			this.o_.O0o___.().Name = "C1DockingTabPage1";
			this.o_.O0o___.().Size = new Size(603, 383);
			this.o_.O0o___.().TabIndex = 0;
			this.o_.O0o___.().Text = "创建项目";
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_0O0o_o00.0Oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.O_O.o_o_Oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.O.0_00o_OOoOO.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.OooO._Oo00oo__.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oOo.oO_oo.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.oOoOO0.O__00_.());
			this.oo_o0o00o0o.oo.().Controls.Add(this.o_._O_O_0o0.());
			this.oo_o0o00o0o.oo.().Location = new Point(2, 26);
			this.oo_o0o00o0o.oo.().Name = "C1DockingTabPage2";
			this.oo_o0o00o0o.oo.().Size = new Size(603, 383);
			this.oo_o0o00o0o.oo.().TabIndex = 1;
			this.oo_o0o00o0o.oo.().Text = "创建表";
			this.o_0O0o_o00.0Oo.().Location = new Point(515, 267);
			this.o_0O0o_o00.0Oo.().Name = "btnDelete";
			this.o_0O0o_o00.0Oo.().Size = new Size(75, 23);
			this.o_0O0o_o00.0Oo.().TabIndex = 6;
			this.o_0O0o_o00.0Oo.().Text = "删除行";
			this.o_0O0o_o00.0Oo.().UseVisualStyleBackColor = true;
			this.O_O.o_o_Oo.().Location = new Point(515, 237);
			this.O_O.o_o_Oo.().Name = "btnMoveDown";
			this.O_O.o_o_Oo.().Size = new Size(75, 23);
			this.O_O.o_o_Oo.().TabIndex = 5;
			this.O_O.o_o_Oo.().Text = "下移行";
			this.O_O.o_o_Oo.().UseVisualStyleBackColor = true;
			this.O.0_00o_OOoOO.().Location = new Point(515, 207);
			this.O.0_00o_OOoOO.().Name = "btnMoveUp";
			this.O.0_00o_OOoOO.().Size = new Size(75, 23);
			this.O.0_00o_OOoOO.().TabIndex = 4;
			this.O.0_00o_OOoOO.().Text = "上移行";
			this.O.0_00o_OOoOO.().UseVisualStyleBackColor = true;
			this.OooO._Oo00oo__.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.OooO._Oo00oo__.().Location = new Point(515, 97);
			this.OooO._Oo00oo__.().Name = "btnRename";
			this.OooO._Oo00oo__.().Size = new Size(75, 23);
			this.OooO._Oo00oo__.().TabIndex = 3;
			this.OooO._Oo00oo__.().Tag = "";
			this.OooO._Oo00oo__.().Text = "重命名";
			this.OooO._Oo00oo__.().UseVisualStyleBackColor = true;
			this.oOo.oO_oo.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oOo.oO_oo.().Location = new Point(515, 67);
			this.oOo.oO_oo.().Name = "btnDel";
			this.oOo.oO_oo.().Size = new Size(75, 23);
			this.oOo.oO_oo.().TabIndex = 2;
			this.oOo.oO_oo.().Text = "删除表";
			this.oOo.oO_oo.().UseVisualStyleBackColor = true;
			this.oOoOO0.O__00_.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oOoOO0.O__00_.().Location = new Point(515, 37);
			this.oOoOO0.O__00_.().Name = "btnAdd";
			this.oOoOO0.O__00_.().Size = new Size(75, 23);
			this.oOoOO0.O__00_.().TabIndex = 1;
			this.oOoOO0.O__00_.().Text = "增加表";
			this.oOoOO0.O__00_.().UseVisualStyleBackColor = true;
			this.o_._O_O_0o0.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.o_._O_O_0o0.().BorderStyle = BorderStyle.None;
			this.o_._O_O_0o0.().Controls.Add(this.OooO._Oo00oo__.());
			this.o_._O_O_0o0.().Controls.Add(this.OOOOo._O0.());
			this.o_._O_O_0o0.().Controls.Add(this.o0OO0o0o.o0.());
			this.o_._O_O_0o0.().Location = new Point(13, 12);
			this.o_._O_O_0o0.().Name = "TablePages";
			this.o_._O_O_0o0.().Size = new Size(487, 356);
			this.o_._O_O_0o0.().TabIndex = 0;
			this.o_._O_O_0o0.().TabsCanFocus = false;
			this.o_._O_O_0o0.().TabsSpacing = 0;
			this.o_._O_O_0o0.().TabStyle = TabStyleEnum.WindowsXP;
			this.o_._O_O_0o0.().VisualStyle = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.o_._O_O_0o0.().VisualStyleBase = C1.Win.C1Command.VisualStyle.WindowsXP;
			this.OooO._Oo00oo__.().Controls.Add(this.oo_O.00oo0__.());
			this.OooO._Oo00oo__.().Location = new Point(0, 25);
			this.OooO._Oo00oo__.().Name = "C1DockingTabPage3";
			this.OooO._Oo00oo__.().Size = new Size(487, 331);
			this.OooO._Oo00oo__.().TabIndex = 0;
			this.OooO._Oo00oo__.().Text = "表A";
			this.oo_O.00oo0__.().Dock = DockStyle.Fill;
			this.oo_O.00oo0__.().Location = new Point(0, 0);
			this.oo_O.00oo0__.().Name = "StructureEditor1";
			this.oo_O.00oo0__.().Size = new Size(487, 331);
			this.oo_O.00oo0__.().TabIndex = 0;
			this.OOOOo._O0.().Controls.Add(this.o_._O_O_0o0.());
			this.OOOOo._O0.().Location = new Point(0, 25);
			this.OOOOo._O0.().Name = "C1DockingTabPage4";
			this.OOOOo._O0.().Size = new Size(487, 331);
			this.OOOOo._O0.().TabIndex = 1;
			this.OOOOo._O0.().Text = "表B";
			this.o_._O_O_0o0.().Dock = DockStyle.Fill;
			this.o_._O_O_0o0.().Location = new Point(0, 0);
			this.o_._O_O_0o0.().Name = "StructureEditor2";
			this.o_._O_O_0o0.().Size = new Size(487, 331);
			this.o_._O_O_0o0.().TabIndex = 1;
			this.o0OO0o0o.o0.().Controls.Add(this.O_oo0o_._0.());
			this.o0OO0o0o.o0.().Location = new Point(0, 25);
			this.o0OO0o0o.o0.().Name = "C1DockingTabPage5";
			this.o0OO0o0o.o0.().Size = new Size(487, 331);
			this.o0OO0o0o.o0.().TabIndex = 2;
			this.o0OO0o0o.o0.().Text = "表C";
			this.O_oo0o_._0.().Dock = DockStyle.Fill;
			this.O_oo0o_._0.().Location = new Point(0, 0);
			this.O_oo0o_._0.().Name = "StructureEditor3";
			this.O_oo0o_._0.().Size = new Size(487, 331);
			this.O_oo0o_._0.().TabIndex = 1;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(633, 477);
			base.Controls.Add(this.oo_o0o00o0o.oo.());
			base.Controls.Add(this.O._0_0oOO0.());
			base.Controls.Add(this.O.o_OoO_o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "OO....o.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "创建项目";
			((ISupportInitialize)this.oo_o0o00o0o.oo.()).EndInit();
			this.oo_o0o00o0o.oo.().ResumeLayout(false);
			this.o_.O0o___.().ResumeLayout(false);
			this.o_.O0o___.().PerformLayout();
			this.oo_o0o00o0o.oo.().ResumeLayout(false);
			((ISupportInitialize)this.o_._O_O_0o0.()).EndInit();
			this.o_._O_O_0o0.().ResumeLayout(false);
			this.OooO._Oo00oo__.().ResumeLayout(false);
			this.OOOOo._O0.().ResumeLayout(false);
			this.o0OO0o0o.o0.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x0600379C RID: 14236 RVA: 0x0018C223 File Offset: 0x0018A423
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x0600379D RID: 14237 RVA: 0x0018C22B File Offset: 0x0018A42B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x0600379E RID: 14238 RVA: 0x0018C234 File Offset: 0x0018A434
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0_o0O__.00OOO.;
		}

		// Token: 0x0600379F RID: 14239 RVA: 0x0018C23C File Offset: 0x0018A43C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0_o0O__.00OOO. = A_0;
		}

		// Token: 0x060037A0 RID: 14240 RVA: 0x0018C245 File Offset: 0x0018A445
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._0O_o00_oo.;
		}

		// Token: 0x060037A1 RID: 14241 RVA: 0x0018C250 File Offset: 0x0018A450
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.0_0.);
			C1Button o._0O_o00_oo. = this.O._0O_o00_oo.;
			if (o._0O_o00_oo. != null)
			{
				o._0O_o00_oo..Click -= value;
			}
			this.O._0O_o00_oo. = A_0;
			o._0O_o00_oo. = this.O._0O_o00_oo.;
			if (o._0O_o00_oo. != null)
			{
				o._0O_o00_oo..Click += value;
			}
		}

		// Token: 0x060037A2 RID: 14242 RVA: 0x0018C293 File Offset: 0x0018A493
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o.o0_0Ooo_.;
		}

		// Token: 0x060037A3 RID: 14243 RVA: 0x0018C29B File Offset: 0x0018A49B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o.o0_0Ooo_. = A_0;
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x0018C2A4 File Offset: 0x0018A4A4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.0_0O0_O.;
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x0018C2AC File Offset: 0x0018A4AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oooo.0o__.);
			C1Button oo.0_0O0_O. = this.Oo.0_0O0_O.;
			if (oo.0_0O0_O. != null)
			{
				oo.0_0O0_O..Click -= value;
			}
			this.Oo.0_0O0_O. = A_0;
			oo.0_0O0_O. = this.Oo.0_0O0_O.;
			if (oo.0_0O0_O. != null)
			{
				oo.0_0O0_O..Click += value;
			}
		}

		// Token: 0x060037A6 RID: 14246 RVA: 0x0018C2EF File Offset: 0x0018A4EF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0O_0O_0.oo.;
		}

		// Token: 0x060037A7 RID: 14247 RVA: 0x0018C2F7 File Offset: 0x0018A4F7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_0O_0O_0.oo. = A_0;
		}

		// Token: 0x060037A8 RID: 14248 RVA: 0x0018C300 File Offset: 0x0018A500
		[CompilerGenerated]
		internal virtual FolderBrowserDialog <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x060037A9 RID: 14249 RVA: 0x0018C308 File Offset: 0x0018A508
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(FolderBrowserDialog A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x060037AA RID: 14250 RVA: 0x0018C311 File Offset: 0x0018A511
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x060037AB RID: 14251 RVA: 0x0018C31C File Offset: 0x0018A51C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			KeyPressEventHandler value = new KeyPressEventHandler(this.OoO_.Oo.);
			EventHandler value2 = new EventHandler(this.O0o.0OO.);
			C1TextBox c1TextBox = this.o0OOoOo_.o0_0_.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyPress -= value;
				c1TextBox.TextChanged -= value2;
			}
			this.o0OOoOo_.o0_0_. = A_0;
			c1TextBox = this.o0OOoOo_.o0_0_.;
			if (c1TextBox != null)
			{
				c1TextBox.KeyPress += value;
				c1TextBox.TextChanged += value2;
			}
		}

		// Token: 0x060037AC RID: 14252 RVA: 0x0018C37A File Offset: 0x0018A57A
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x060037AD RID: 14253 RVA: 0x0018C382 File Offset: 0x0018A582
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x060037AE RID: 14254 RVA: 0x0018C38B File Offset: 0x0018A58B
		[CompilerGenerated]
		public virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x060037AF RID: 14255 RVA: 0x0018C393 File Offset: 0x0018A593
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x060037B0 RID: 14256 RVA: 0x0018C39C File Offset: 0x0018A59C
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.O._0O_o00_oo.;
		}

		// Token: 0x060037B1 RID: 14257 RVA: 0x0018C3A4 File Offset: 0x0018A5A4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.O._0O_o00_oo. = A_0;
		}

		// Token: 0x060037B2 RID: 14258 RVA: 0x0018C3AD File Offset: 0x0018A5AD
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.O0o0.0o0_O_.;
		}

		// Token: 0x060037B3 RID: 14259 RVA: 0x0018C3B5 File Offset: 0x0018A5B5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.O0o0.0o0_O_. = A_0;
		}

		// Token: 0x060037B4 RID: 14260 RVA: 0x0018C3BE File Offset: 0x0018A5BE
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o0_o0O__.00OOO.;
		}

		// Token: 0x060037B5 RID: 14261 RVA: 0x0018C3C6 File Offset: 0x0018A5C6
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o0_o0O__.00OOO. = A_0;
		}

		// Token: 0x060037B6 RID: 14262 RVA: 0x0018C3CF File Offset: 0x0018A5CF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0.oo__0.;
		}

		// Token: 0x060037B7 RID: 14263 RVA: 0x0018C3D8 File Offset: 0x0018A5D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o___o._O0o_.);
			C1Button c1Button = this.oO0.oo__0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0.oo__0. = A_0;
			c1Button = this.oO0.oo__0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037B8 RID: 14264 RVA: 0x0018C41B File Offset: 0x0018A61B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.00_oo.;
		}

		// Token: 0x060037B9 RID: 14265 RVA: 0x0018C424 File Offset: 0x0018A624
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__o.0o_.);
			C1Button o_.00_oo. = this.O_.00_oo.;
			if (o_.00_oo. != null)
			{
				o_.00_oo..Click -= value;
			}
			this.O_.00_oo. = A_0;
			o_.00_oo. = this.O_.00_oo.;
			if (o_.00_oo. != null)
			{
				o_.00_oo..Click += value;
			}
		}

		// Token: 0x060037BA RID: 14266 RVA: 0x0018C467 File Offset: 0x0018A667
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__O0._o.;
		}

		// Token: 0x060037BB RID: 14267 RVA: 0x0018C470 File Offset: 0x0018A670
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__o0._.);
			C1Button c1Button = this.o__O0._o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o__O0._o. = A_0;
			c1Button = this.o__O0._o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037BC RID: 14268 RVA: 0x0018C4B3 File Offset: 0x0018A6B3
		[CompilerGenerated]
		internal virtual C1DockingTab <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x060037BD RID: 14269 RVA: 0x0018C4BB File Offset: 0x0018A6BB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTab A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x060037BE RID: 14270 RVA: 0x0018C4C4 File Offset: 0x0018A6C4
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o.o0_0Ooo_.;
		}

		// Token: 0x060037BF RID: 14271 RVA: 0x0018C4CC File Offset: 0x0018A6CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o.o0_0Ooo_. = A_0;
		}

		// Token: 0x060037C0 RID: 14272 RVA: 0x0018C4D5 File Offset: 0x0018A6D5
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x060037C1 RID: 14273 RVA: 0x0018C4DD File Offset: 0x0018A6DD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.o0OOoOo_.o0_0_. = A_0;
		}

		// Token: 0x060037C2 RID: 14274 RVA: 0x0018C4E6 File Offset: 0x0018A6E6
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o0.O0.;
		}

		// Token: 0x060037C3 RID: 14275 RVA: 0x0018C4EE File Offset: 0x0018A6EE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o0.O0. = A_0;
		}

		// Token: 0x060037C4 RID: 14276 RVA: 0x0018C4F7 File Offset: 0x0018A6F7
		[CompilerGenerated]
		internal virtual C1DockingTabPage <<EMPTY_NAME>>()
		{
			return this.o_.0O0o0o_o.;
		}

		// Token: 0x060037C5 RID: 14277 RVA: 0x0018C4FF File Offset: 0x0018A6FF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			this.o_.0O0o0o_o. = A_0;
		}

		// Token: 0x060037C6 RID: 14278 RVA: 0x0018C508 File Offset: 0x0018A708
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.o0o.o0_O.;
		}

		// Token: 0x060037C7 RID: 14279 RVA: 0x0018C510 File Offset: 0x0018A710
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.o0o.o0_O. = A_0;
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x0018C519 File Offset: 0x0018A719
		[CompilerGenerated]
		internal virtual O_Oo <<EMPTY_NAME>>()
		{
			return this.OO.O0OooO0O.;
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x0018C521 File Offset: 0x0018A721
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_Oo A_0)
		{
			this.OO.O0OooO0O. = A_0;
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x0018C52A File Offset: 0x0018A72A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_Oo.o0.;
		}

		// Token: 0x060037CB RID: 14283 RVA: 0x0018C534 File Offset: 0x0018A734
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.O0_OO_O__0.);
			C1Button c1Button = this.o_Oo.o0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_Oo.o0. = A_0;
			c1Button = this.o_Oo.o0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060037CC RID: 14284 RVA: 0x0018C577 File Offset: 0x0018A777
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_.OO00o_0.;
		}

		// Token: 0x060037CD RID: 14285 RVA: 0x0018C580 File Offset: 0x0018A780
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.Oo_00OoO00O.);
			C1Button o_.OO00o_0. = this.O_.OO00o_0.;
			if (o_.OO00o_0. != null)
			{
				o_.OO00o_0..Click -= value;
			}
			this.O_.OO00o_0. = A_0;
			o_.OO00o_0. = this.O_.OO00o_0.;
			if (o_.OO00o_0. != null)
			{
				o_.OO00o_0..Click += value;
			}
		}

		// Token: 0x060037CE RID: 14286 RVA: 0x0018C5C3 File Offset: 0x0018A7C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_O0._Oo00.;
		}

		// Token: 0x060037CF RID: 14287 RVA: 0x0018C5CC File Offset: 0x0018A7CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_.0o__.);
			C1Button oo_O0._Oo00. = this.Oo_O0._Oo00.;
			if (oo_O0._Oo00. != null)
			{
				oo_O0._Oo00..Click -= value;
			}
			this.Oo_O0._Oo00. = A_0;
			oo_O0._Oo00. = this.Oo_O0._Oo00.;
			if (oo_O0._Oo00. != null)
			{
				oo_O0._Oo00..Click += value;
			}
		}

		// Token: 0x060037D0 RID: 14288 RVA: 0x0018C610 File Offset: 0x0018A810
		public O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3002\u3002()
		{
			base.Load += this.o_0O0o_o00.0Oo.;
			base.FormClosed += this.O._0_0oOO0.;
			this.oO._0o0_o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.oo_o0o00o0o.oo.()
			});
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.o_._O_O_0o0.()
			});
		}

		// Token: 0x060037D1 RID: 14289 RVA: 0x0018C69E File Offset: 0x0018A89E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oo_o0o00o0o.oo.().ShowDialog() == DialogResult.OK)
			{
				this.oo_O.00oo0__.().Value = this.oo_o0o00o0o.oo.().SelectedPath;
				this.Oo_O0O.0o.();
				this.O_oo0o_._0.();
			}
		}

		// Token: 0x060037D2 RID: 14290 RVA: 0x0018C6D0 File Offset: 0x0018A8D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oo_o0o00o0o.oo.().RootFolder = Environment.SpecialFolder.MyComputer;
			this.oo_O.00oo0__.().Value = Environment.GetFolderPath(Environment.SpecialFolder.Personal) + "\\Foxtable项目";
			this.Oo_O0O.0o.();
			this.O_oo0o_._0.();
			this.oo_O.00oo0__.().Ooo.0_0oOo_. = true;
			this.oo_O.00oo0__.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.oo_O.00oo0__.().Ooo.0_0oOo_.);
			this.o_._O_O_0o0.().Ooo.0_0oOo_. = true;
			this.o_._O_O_0o0.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.o_._O_O_0o0.().Ooo.0_0oOo_.);
			this.O_oo0o_._0.().Ooo.0_0oOo_. = true;
			this.O_oo0o_._0.().O__o_.OoOo.();
			OooOOoOOo.OOO._OO_.(this.O_oo0o_._0.().Ooo.0_0oOo_.);
		}

		// Token: 0x060037D3 RID: 14291 RVA: 0x0018C788 File Offset: 0x0018A988
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.oo_O.00oo0__.().Text, "", true) == 0 | Operators.CompareString(this.o_._O_O_0o0.().Text, "", true) == 0)
			{
				MessageBox.Show("请输入新的项目名称和位置！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (c.oo0o__o00O._.().FileSystem.DirectoryExists(this.oo_O.00oo0__.().Text + this.o_._O_O_0o0.().Text))
			{
				if (MessageBox.Show("文件夹 " + this.oo_O.00oo0__.().Text + this.o_._O_O_0o0.().Text + " 已经存在，是否覆盖？", "确认", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					base.DialogResult = DialogResult.OK;
					return;
				}
			}
			else
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x060037D4 RID: 14292 RVA: 0x0018C850 File Offset: 0x0018AA50
		private void <<EMPTY_NAME>>()
		{
			int num = 0;
			try
			{
				foreach (string text in c.oo0o__o00O._.().FileSystem.GetDirectories(this.oo_O.00oo0__.().Text, SearchOption.SearchTopLevelOnly, new string[]
				{
					"管理项目*"
				}))
				{
					if (Versioned.IsNumeric(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1)))
					{
						num = Convert.ToInt32(Math.Max((double)num, Conversion.Val(text.Substring(text.LastIndexOf("\\") + "管理项目".Length + 1))));
					}
				}
			}
			finally
			{
				IEnumerator<string> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			this.o0OOoOo_.o0_0_. = "管理项目" + Conversions.ToString(num + 1);
			this.o_._O_O_0o0.().Text = this.o0OOoOo_.o0_0_.;
		}

		// Token: 0x060037D5 RID: 14293 RVA: 0x0018C93C File Offset: 0x0018AB3C
		public void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.oo_O.00oo0__.().Text, "", true) == 0 | Operators.CompareString(this.o_._O_O_0o0.().Text, "", true) == 0)
			{
				this.O_oo0o_._0.().Text = "";
				return;
			}
			if (!this.oo_O.00oo0__.().Text.EndsWith("\\"))
			{
				this.oo_O.00oo0__.().Value = this.oo_O.00oo0__.().Text + "\\";
			}
			this.O_oo0o_._0.().Text = string.Concat(new string[]
			{
				"将创建: ",
				this.oo_O.00oo0__.().Text,
				this.o_._O_O_0o0.().Text,
				"\\",
				this.o_._O_O_0o0.().Text,
				o0oO0O0_0__.O_oOoOoo._O.()
			});
		}

		// Token: 0x060037D6 RID: 14294 RVA: 0x0018CA1E File Offset: 0x0018AC1E
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (A_1.KeyChar == '.')
			{
				A_1.Handled = true;
			}
		}

		// Token: 0x060037D7 RID: 14295 RVA: 0x0018CA31 File Offset: 0x0018AC31
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O_oo0o_._0.();
		}

		// Token: 0x060037D8 RID: 14296 RVA: 0x0018CA3C File Offset: 0x0018AC3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002("", "");
			o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.O_0oo.0o. = this.oo_o0o00o0o.oo.();
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				string text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				C1DockingTabPage c1DockingTabPage = new C1DockingTabPage();
				O_Oo o_Oo = new O_Oo();
				o_Oo.Ooo.0_0oOo_. = true;
				o_Oo.Ooo.0_0oOo_. = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
				c1DockingTabPage.Controls.Add(o_Oo);
				c1DockingTabPage.Controls[0].Dock = DockStyle.Fill;
				c1DockingTabPage.Text = text;
				Main.O0.oOO00..O_00_ooO_o_.O.(o_Oo.Controls, "(default)");
				this.o_._O_O_0o0.().TabPages.Add(c1DockingTabPage);
				o_Oo.O__o_.OoOo.();
				OooOOoOOo.OOO._OO_.(o_Oo.Ooo.0_0oOo_.);
				this.o_._O_O_0o0.().SelectedIndex = this.o_._O_O_0o0.().TabPages.Count - 1;
			}
		}

		// Token: 0x060037D9 RID: 14297 RVA: 0x0018CB18 File Offset: 0x0018AD18
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.o_._O_O_0o0.().TabPages.Count == 1)
			{
				MessageBox.Show("至少要保留一个表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.o_._O_O_0o0.().TabPages.Remove(this.o_._O_O_0o0.().SelectedTab);
		}

		// Token: 0x060037DA RID: 14298 RVA: 0x0018CB68 File Offset: 0x0018AD68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(this.o_._O_O_0o0.().SelectedTab.Text, ((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).Ooo.0_0oOo_.);
			o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.O_0oo.0o. = this.oo_o0o00o0o.oo.();
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				this.o_._O_O_0o0.().SelectedTab.Text = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).Ooo.0_0oOo_. = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
			}
		}

		// Token: 0x060037DB RID: 14299 RVA: 0x0018CBFC File Offset: 0x0018ADFC
		internal List<string> <<EMPTY_NAME>>()
		{
			List<string> list = new List<string>();
			int num = this.o_._O_O_0o0.().TabCount - 1;
			for (int i = 0; i <= num; i++)
			{
				list.Add(this.o_._O_O_0o0.().TabPages[i].Text);
			}
			return list;
		}

		// Token: 0x060037DC RID: 14300 RVA: 0x0018CC46 File Offset: 0x0018AE46
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).ooOO_.oO0.();
		}

		// Token: 0x060037DD RID: 14301 RVA: 0x0018CC68 File Offset: 0x0018AE68
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).ooOO0o0o.o_.();
		}

		// Token: 0x060037DE RID: 14302 RVA: 0x0018CC8A File Offset: 0x0018AE8A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			((O_Oo)this.o_._O_O_0o0.().SelectedTab.Controls[0]).o_O00oo___.0O.();
		}

		// Token: 0x060037DF RID: 14303 RVA: 0x0018CCAC File Offset: 0x0018AEAC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040016B5 RID: 5813
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016B6 RID: 5814
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040016B7 RID: 5815
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040016B8 RID: 5816
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016B9 RID: 5817
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040016BA RID: 5818
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016BB RID: 5819
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016BC RID: 5820
		[CompilerGenerated]
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x040016BD RID: 5821
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040016BE RID: 5822
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040016BF RID: 5823
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x040016C0 RID: 5824
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040016C1 RID: 5825
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040016C2 RID: 5826
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040016C3 RID: 5827
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016C4 RID: 5828
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016C5 RID: 5829
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016C6 RID: 5830
		[CompilerGenerated]
		private C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040016C7 RID: 5831
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040016C8 RID: 5832
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040016C9 RID: 5833
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040016CA RID: 5834
		[CompilerGenerated]
		private C1DockingTabPage <<EMPTY_NAME>>;

		// Token: 0x040016CB RID: 5835
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040016CC RID: 5836
		[CompilerGenerated]
		private O_Oo <<EMPTY_NAME>>;

		// Token: 0x040016CD RID: 5837
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016CE RID: 5838
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016CF RID: 5839
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040016D0 RID: 5840
		private string <<EMPTY_NAME>>;

		// Token: 0x040016D1 RID: 5841
		private const string <<EMPTY_NAME>> = "管理项目";
	}
}
