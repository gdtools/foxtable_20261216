using System;
using System.ComponentModel;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200047A RID: 1146
	internal class RibbonBase
	{
		// Token: 0x06004E57 RID: 20055 RVA: 0x00237A91 File Offset: 0x00235C91
		public RibbonBase(DataRow A_0)
		{
			this.OoO000o0O._O. = A_0;
			if (!A_0.IsNull("Name"))
			{
				this.Name = Conversions.ToString(A_0["Name"]);
			}
		}

		// Token: 0x170010B8 RID: 4280
		// (get) Token: 0x06004E58 RID: 20056 RVA: 0x00237AC3 File Offset: 0x00235CC3
		[Browsable(false)]
		internal DataRow DataRow
		{
			get
			{
				return this.OoO000o0O._O.;
			}
		}

		// Token: 0x170010B9 RID: 4281
		// (get) Token: 0x06004E59 RID: 20057 RVA: 0x00237ACB File Offset: 0x00235CCB
		[Browsable(false)]
		internal RibbonItemTypeEnum RibbonItemType
		{
			get
			{
				return (RibbonItemTypeEnum)Conversions.ToInteger(this.DataRow["Type"]);
			}
		}

		// Token: 0x170010BA RID: 4282
		// (get) Token: 0x06004E5A RID: 20058 RVA: 0x00237AE2 File Offset: 0x00235CE2
		// (set) Token: 0x06004E5B RID: 20059 RVA: 0x00237AEA File Offset: 0x00235CEA
		[DisplayName("名称")]
		[Category("属性")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(1.0)]
		public string Name
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010BB RID: 4283
		// (get) Token: 0x06004E5C RID: 20060 RVA: 0x00237AF3 File Offset: 0x00235CF3
		[DisplayName("类型")]
		[Category("属性")]
		[ooOO_0o__oO(true)]
		[o_oo_oOo__(1.0)]
		public string Type
		{
			get
			{
				return RibbonBase.OoO000o0O._O.((RibbonItemTypeEnum)Conversions.ToInteger(this.OoO000o0O._O.["Type"]));
			}
		}

		// Token: 0x06004E5D RID: 20061 RVA: 0x00237B10 File Offset: 0x00235D10
		internal static string <<EMPTY_NAME>>(RibbonItemTypeEnum A_0)
		{
			string result;
			switch (A_0)
			{
			case RibbonItemTypeEnum.ApplicationMenu:
				result = "程序菜单";
				break;
			case RibbonItemTypeEnum.QAT:
				result = "快速访问栏";
				break;
			case RibbonItemTypeEnum.ConfigBar:
				result = "配置栏";
				break;
			case RibbonItemTypeEnum.PaperList:
				result = "纸张列表";
				break;
			case RibbonItemTypeEnum.Tab:
				result = "功能区";
				break;
			case RibbonItemTypeEnum.WindowList:
				result = "窗口列表";
				break;
			case RibbonItemTypeEnum.Group:
				result = "功能组";
				break;
			case RibbonItemTypeEnum.ToggleGroup:
				result = "状态分组栏";
				break;
			case RibbonItemTypeEnum.ToolBar:
				result = "工具栏";
				break;
			case RibbonItemTypeEnum.Button:
				result = "标准按钮";
				break;
			case RibbonItemTypeEnum.CheckBox:
				result = "检查框";
				break;
			case RibbonItemTypeEnum.ColorPicker:
				result = "颜色选取按钮";
				break;
			case RibbonItemTypeEnum.ComboBox:
				result = "组合框";
				break;
			case RibbonItemTypeEnum.TextBox:
				result = "文本框";
				break;
			case RibbonItemTypeEnum.FontComboBox:
				result = "字体选择框";
				break;
			case RibbonItemTypeEnum.Label:
				result = "标签";
				break;
			case RibbonItemTypeEnum.MenuButton:
				result = "菜单按钮";
				break;
			case RibbonItemTypeEnum.Separator:
				result = "分割条";
				break;
			case RibbonItemTypeEnum.SplitButton:
				result = "组合按钮";
				break;
			case RibbonItemTypeEnum.ToggleButton:
				result = "状态按钮";
				break;
			case RibbonItemTypeEnum.TableViewList:
				result = "视图列表";
				break;
			case RibbonItemTypeEnum.GroupTableList:
				result = "分组统计历史列表";
				break;
			case RibbonItemTypeEnum.CrossTableList:
				result = "交叉统计历史列表";
				break;
			case RibbonItemTypeEnum.SubtotalModeList:
				result = "汇总模式历史列表";
				break;
			case RibbonItemTypeEnum.ExcelReportList:
				result = "Excel报表列表";
				break;
			case RibbonItemTypeEnum.CodeReportList:
				result = "专业报表列表";
				break;
			case RibbonItemTypeEnum.DatePicker:
				result = "日期输入框";
				break;
			case RibbonItemTypeEnum.NumericBox:
				result = "数值输入框";
				break;
			case RibbonItemTypeEnum.ProgressBar:
				result = "进度条";
				break;
			case RibbonItemTypeEnum.WordReportList:
				result = "Word文章列表";
				break;
			case RibbonItemTypeEnum.Gallery:
				result = "Gallery";
				break;
			case RibbonItemTypeEnum.GalleryItem:
				result = "GalleryItem";
				break;
			case RibbonItemTypeEnum.TimePicker:
				result = "时间输入框";
				break;
			case RibbonItemTypeEnum.TrackBar:
				result = "滑动条";
				break;
			case RibbonItemTypeEnum.TopToolBar:
				result = "上工具栏";
				break;
			case RibbonItemTypeEnum.BottomToolBar:
				result = "下工具栏";
				break;
			case RibbonItemTypeEnum.TopTab:
				result = "功能区组";
				break;
			default:
				switch (A_0)
				{
				case RibbonItemTypeEnum.ContextMenu:
					result = "快捷菜单";
					break;
				case RibbonItemTypeEnum.ContextCommand:
					result = "标准项目";
					break;
				case RibbonItemTypeEnum.ContextCommandMenu:
					result = "子菜单";
					break;
				default:
					result = "";
					break;
				}
				break;
			}
			return result;
		}

		// Token: 0x04001FFE RID: 8190
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04001FFF RID: 8191
		private string <<EMPTY_NAME>>;
	}
}
