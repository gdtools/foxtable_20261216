using System;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200008A RID: 138
	internal class O_O_o_o_O_o : C1DockingTab
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00022628 File Offset: 0x00020828
		public O_O_o_o_O_o()
		{
			base.ControlRemoved += this.O0_O_0.O0__0_.;
			base.SelectedIndexChanging += this.O0_O_0.O0__0_.;
			base.ParentChanged += this.O0_O_0.O0__0_.;
			base.VisualStyle = VisualStyle.Custom;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00022678 File Offset: 0x00020878
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
			if (!Main.O0.oOO00..o0O._o__O000o. && base.FindForm() != null && base.SelectedTab != null)
			{
				this.O0_O_0.O0__0_.(base.SelectedTab);
			}
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000226A2 File Offset: 0x000208A2
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			if (base.FindForm() != null && A_1.NewIndex >= 0)
			{
				this.O0_O_0.O0__0_.(base.TabPages[A_1.NewIndex]);
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000226CC File Offset: 0x000208CC
		internal void <<EMPTY_NAME>>(C1DockingTabPage A_0)
		{
			if (A_0.Controls.Count == 1)
			{
				if (A_0.Controls[0] is FormPanel)
				{
					Foxtable.WinForm.Form form = OO_00oOO.Forms[A_0.Controls[0].Name];
					if (form.FormStyle == FormStyleEnum.停靠 || form.FormStyle == FormStyleEnum.共有)
					{
						base.ShowCaption = form.ShowDockCaption;
						base.CanCloseTabs = form.ShowCloseButton;
					}
					return;
				}
				if (A_0.Controls[0] is FileManager)
				{
					base.ShowCaption = ((FileManager)A_0.Controls[0]).DataColumn.ShowCaption;
					base.CanCloseTabs = ((FileManager)A_0.Controls[0]).DataColumn.AllowClose;
					return;
				}
				if (A_0.Controls[0] is PictureViewer)
				{
					base.ShowCaption = ((PictureViewer)A_0.Controls[0]).DataColumn.ShowCaption;
					base.CanCloseTabs = ((PictureViewer)A_0.Controls[0]).DataColumn.AllowClose;
					return;
				}
				if (A_0.Controls[0] is oO_)
				{
					base.ShowCaption = ((oO_)A_0.Controls[0]).O0OO0.oo.().ShowCaption;
					base.CanCloseTabs = ((oO_)A_0.Controls[0]).O0OO0.oo.().AllowClose;
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00022847 File Offset: 0x00020A47
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Main.O0.oOO00. != null && base.FindForm() != null)
			{
				Main.O0.oOO00..o_._OO.(new object[]
				{
					this
				});
			}
		}
	}
}
