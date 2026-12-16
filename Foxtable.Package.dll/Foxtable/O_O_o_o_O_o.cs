using System;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200007D RID: 125
	internal class O_O_o_o_O_o : C1DockingTab
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x0000FB18 File Offset: 0x0000DD18
		public O_O_o_o_O_o()
		{
			base.ControlRemoved += this.O0_O_0.O0__0_.;
			base.SelectedIndexChanging += this.O0_O_0.O0__0_.;
			base.ParentChanged += this.O0_O_0.O0__0_.;
			base.VisualStyle = VisualStyle.Custom;
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0000FB68 File Offset: 0x0000DD68
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
			if (!Main.O0.oOO00..o0O._o__O000o. && base.FindForm() != null && base.SelectedTab != null)
			{
				this.O0_O_0.O0__0_.(base.SelectedTab);
			}
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0000FB92 File Offset: 0x0000DD92
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			if (base.FindForm() != null && A_1.NewIndex >= 0)
			{
				this.O0_O_0.O0__0_.(base.TabPages[A_1.NewIndex]);
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0000FBBC File Offset: 0x0000DDBC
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

		// Token: 0x06000432 RID: 1074 RVA: 0x0000FD37 File Offset: 0x0000DF37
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
