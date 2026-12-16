using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x0200053E RID: 1342
	[o_00__("1480")]
	[ComVisible(true)]
	public class WebBrowser : Control
	{
		// Token: 0x06005A28 RID: 23080 RVA: 0x00262468 File Offset: 0x00260668
		public WebBrowser(O00_o0 A_0) : base(A_0, ControlTypeEnum.WebBrowser)
		{
			this.OO_0._0_oO. = A_0;
		}

		/// <summary>
		/// 后退一页
		/// </summary>
		// Token: 0x06005A29 RID: 23081 RVA: 0x0026247A File Offset: 0x0026067A
		public void GoBack()
		{
			this.OO_0._0_oO..GoBack();
		}

		/// <summary>
		/// 前进一页
		/// </summary>
		// Token: 0x06005A2A RID: 23082 RVA: 0x00262488 File Offset: 0x00260688
		public void GoForward()
		{
			this.OO_0._0_oO..GoForward();
		}

		/// <summary>
		/// 回到首页，首页地址由计算机的Internet选项决定
		/// </summary>
		// Token: 0x06005A2B RID: 23083 RVA: 0x00262496 File Offset: 0x00260696
		public void GoHome()
		{
			this.OO_0._0_oO..GoHome();
		}

		/// <summary>
		/// 网页地址
		/// </summary>
		// Token: 0x17001545 RID: 5445
		// (get) Token: 0x06005A2C RID: 23084 RVA: 0x002624A4 File Offset: 0x002606A4
		// (set) Token: 0x06005A2D RID: 23085 RVA: 0x002624D8 File Offset: 0x002606D8
		public string Address
		{
			get
			{
				string result;
				if (this.OO_0._0_oO..Url != null)
				{
					result = this.OO_0._0_oO..Url.AbsoluteUri;
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0)
				{
					try
					{
						this.OO_0._0_oO..Url = new Uri(value);
						return;
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
						return;
					}
				}
				this.OO_0._0_oO..Url = null;
			}
		}

		/// <summary>
		/// 打印
		/// </summary>
		// Token: 0x06005A2E RID: 23086 RVA: 0x00262540 File Offset: 0x00260740
		public void Print()
		{
			this.OO_0._0_oO..ShowPrintDialog();
		}

		/// <summary>
		/// 打印预览
		/// </summary>
		// Token: 0x06005A2F RID: 23087 RVA: 0x0026254D File Offset: 0x0026074D
		public void Preview()
		{
			this.OO_0._0_oO..ShowPrintPreviewDialog();
		}

		/// <summary>
		/// 显示另存为对话框
		/// </summary>
		// Token: 0x06005A30 RID: 23088 RVA: 0x0026255A File Offset: 0x0026075A
		public void ShowSaveAsDialog()
		{
			this.OO_0._0_oO..ShowSaveAsDialog();
		}

		/// <summary>
		/// 逻辑型，如果设置为True，打开Word或Excel文件后，会显示菜单和工具栏。
		/// </summary>
		// Token: 0x17001546 RID: 5446
		// (get) Token: 0x06005A31 RID: 23089 RVA: 0x00262567 File Offset: 0x00260767
		// (set) Token: 0x06005A32 RID: 23090 RVA: 0x00262574 File Offset: 0x00260774
		public bool OfficeToolBar
		{
			get
			{
				return this.OO_0._0_oO..o0o.O.();
			}
			set
			{
				this.OO_0._0_oO..o0o.O.(value);
			}
		}

		/// <summary>
		/// 保存浏览器中的office文件
		/// </summary>
		// Token: 0x06005A33 RID: 23091 RVA: 0x00262582 File Offset: 0x00260782
		public void SaveOffice()
		{
			this.OO_0._0_oO..o.00OOO_.();
		}

		/// <summary>
		/// 打印浏览器中的office文件
		/// </summary>
		// Token: 0x06005A34 RID: 23092 RVA: 0x0026258F File Offset: 0x0026078F
		public void PrintOffice()
		{
			this.OO_0._0_oO..o00._0oO.();
		}

		// Token: 0x0400233E RID: 9022
		private O00_o0 <<EMPTY_NAME>>;
	}
}
