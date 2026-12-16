using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001A3 RID: 419
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class gv : DropDownForm
	{
		// Token: 0x060014AF RID: 5295 RVA: 0x00095828 File Offset: 0x00093A28
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OoOoO.O0OOO0o0. != null)
				{
					this.OoOoO.O0OOO0o0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x00095868 File Offset: 0x00093A68
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OoOoO.O0OOO0o0. = new Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(gv));
			this.OoOoO.O0OOO0o0.(new System.Windows.Forms.TreeView());
			this.OoOoO.O0OOO0o0.(new ImageList(this.OoOoO.O0OOO0o0.));
			base.SuspendLayout();
			this.OoOoO.O0OOO0o0.().Dock = DockStyle.Fill;
			this.OoOoO.O0OOO0o0.().ImageIndex = 0;
			this.OoOoO.O0OOO0o0.().ImageList = this.O.0oo0O_.();
			this.OoOoO.O0OOO0o0.().Location = new Point(0, 0);
			this.OoOoO.O0OOO0o0.().Margin = new Padding(4, 4, 4, 4);
			this.OoOoO.O0OOO0o0.().Name = "TreeView1";
			this.OoOoO.O0OOO0o0.().SelectedImageIndex = 0;
			this.OoOoO.O0OOO0o0.().Size = new Size(285, 598);
			this.OoOoO.O0OOO0o0.().TabIndex = 0;
			this.O.0oo0O_.().ImageStream = (ImageListStreamer)componentResourceManager.GetObject("ImageList1.ImageStream");
			this.O.0oo0O_.().TransparentColor = Color.Transparent;
			this.O.0oo0O_.().Images.SetKeyName(0, "Form");
			this.O.0oo0O_.().Images.SetKeyName(1, "Folder");
			base.AutoScaleDimensions = new SizeF(8f, 15f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(285, 598);
			base.Controls.Add(this.OoOoO.O0OOO0o0.());
			base.Margin = new Padding(4, 4, 4, 4);
			base.Name = "o.oO...O";
			this.Text = "frmWinFormSelector";
			base.ResumeLayout(false);
		}

		// Token: 0x060014B1 RID: 5297 RVA: 0x00095A08 File Offset: 0x00093C08
		[CompilerGenerated]
		internal virtual System.Windows.Forms.TreeView <<EMPTY_NAME>>()
		{
			return this.OoOoO.O0OOO0o0.;
		}

		// Token: 0x060014B2 RID: 5298 RVA: 0x00095A10 File Offset: 0x00093C10
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.TreeView A_0)
		{
			this.OoOoO.O0OOO0o0. = A_0;
		}

		// Token: 0x060014B3 RID: 5299 RVA: 0x00095A19 File Offset: 0x00093C19
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.OoOoO.O0OOO0o0.;
		}

		// Token: 0x060014B4 RID: 5300 RVA: 0x00095A21 File Offset: 0x00093C21
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.OoOoO.O0OOO0o0. = A_0;
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x00095A2C File Offset: 0x00093C2C
		public gv(string A_0)
		{
			this.OoOoO.O0OOO0o0.();
			string text = string.Concat(new string[]
			{
				"([Type] = ",
				Conversions.ToString(229),
				"Or [Type] = ",
				Conversions.ToString(233),
				"Or [Type] = ",
				Conversions.ToString(35),
				") And pth > ''"
			});
			Foxtable.WinForm.TreeView treeView = new Foxtable.WinForm.TreeView(this.OoOoO.O0OOO0o0.());
			treeView.CreateDataTree(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()], "pth", "\\", text, "", "", "");
			try
			{
				foreach (Foxtable.WinForm.TreeNode treeNode in treeView.AllNodes)
				{
					treeNode.BaseNode.Tag = null;
				}
			}
			finally
			{
				List<Foxtable.WinForm.TreeNode>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			List<oOOoO_> list = new List<oOOoO_>();
			this.OoOoO.O0OOO0o0.(this.OoOoO.O0OOO0o0.().Nodes, list);
			try
			{
				foreach (oOOoO_ oOOoO_ in list)
				{
					oOOoO_.ImageIndex = 1;
					oOOoO_.SelectedImageIndex = 1;
				}
			}
			finally
			{
				List<oOOoO_>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			text = "[Type] = " + Conversions.ToString(229) + "Or [Type] = " + Conversions.ToString(233);
			foreach (DataRow dataRow in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Select(text, "srt", DataViewRowState.CurrentRows))
			{
				oOOoO_ oOOoO_2 = new oOOoO_();
				oOOoO_2.Name = dataRow["Name"].ToString();
				oOOoO_2.Text = dataRow["Name"].ToString();
				oOOoO_2.Tag = dataRow;
				try
				{
					foreach (System.Windows.Forms.TreeNode treeNode2 in list)
					{
						if (Operators.CompareString(treeNode2.FullPath, dataRow["pth"].ToString(), true) == 0)
						{
							treeNode2.Nodes.Add(oOOoO_2);
						}
					}
				}
				finally
				{
					List<oOOoO_>.Enumerator enumerator3;
					((IDisposable)enumerator3).Dispose();
				}
				if (oOOoO_2.Parent == null)
				{
					this.OoOoO.O0OOO0o0.().Nodes.Add(oOOoO_2);
				}
				oOOoO_2.ImageIndex = 0;
				oOOoO_2.SelectedImageIndex = 0;
			}
			if (Operators.CompareString(A_0, "", true) > 0)
			{
				list.Clear();
				this.OoOoO.O0OOO0o0.(this.OoOoO.O0OOO0o0.().Nodes, list);
				try
				{
					foreach (System.Windows.Forms.TreeNode treeNode3 in list)
					{
						if (Operators.CompareString(treeNode3.Text, A_0, true) == 0 && treeNode3.ImageIndex == 0)
						{
							this.OoOoO.O0OOO0o0.().SelectedNode = treeNode3;
							break;
						}
					}
				}
				finally
				{
					List<oOOoO_>.Enumerator enumerator4;
					((IDisposable)enumerator4).Dispose();
				}
			}
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x00095D3C File Offset: 0x00093F3C
		private void <<EMPTY_NAME>>(TreeNodeCollection A_0, List<oOOoO_> A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					oOOoO_ oOOoO_ = (oOOoO_)obj;
					A_1.Add(oOOoO_);
					if (oOOoO_.Nodes.Count > 0)
					{
						this.OoOoO.O0OOO0o0.(oOOoO_.Nodes, A_1);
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
		}

		// Token: 0x0400082F RID: 2095
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000830 RID: 2096
		[CompilerGenerated]
		private System.Windows.Forms.TreeView <<EMPTY_NAME>>;

		// Token: 0x04000831 RID: 2097
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;
	}
}
