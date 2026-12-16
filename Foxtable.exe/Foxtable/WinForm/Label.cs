using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 标签
	/// </summary>
	// Token: 0x0200052B RID: 1323
	[ComVisible(true)]
	public class Label : Control, O_OooOo0_
	{
		// Token: 0x06005828 RID: 22568 RVA: 0x0025E579 File Offset: 0x0025C779
		public Label(oOoOO_0o_O0 A_0) : base(A_0, ControlTypeEnum.Label)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		/// <summary>
		/// 文本内容
		/// </summary>
		// Token: 0x1700145F RID: 5215
		// (get) Token: 0x06005829 RID: 22569 RVA: 0x0025E58A File Offset: 0x0025C78A
		// (set) Token: 0x0600582A RID: 22570 RVA: 0x0025E597 File Offset: 0x0025C797
		public string Text
		{
			get
			{
				return this.oO_o0oO0O.oO..Text;
			}
			set
			{
				this.oO_o0oO0O.oO..Value = value;
			}
		}

		/// <summary>
		/// 绑定字段
		/// </summary>
		// Token: 0x17001460 RID: 5216
		// (get) Token: 0x0600582B RID: 22571 RVA: 0x0025E5A5 File Offset: 0x0025C7A5
		// (set) Token: 0x0600582C RID: 22572 RVA: 0x0025E5B0 File Offset: 0x0025C7B0
		[o_00__("1860")]
		public override string BindingField
		{
			get
			{
				return base.BindingField;
			}
			set
			{
				this.oO_o0oO0O.oO..DataBindings.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (base.Form.Pane.FindForm() == null)
					{
						base.Form.o_oOOo0.O..Add(this, value);
						return;
					}
					if (oooO0.o_0o_.oOOoo0o.(ControlTypeEnum.Label, value, null))
					{
						if (value.StartsWith("全局变量."))
						{
							string text = value.Substring(value.IndexOf('.') + 1);
							if (OO_00oOO.Vars.VariableTable.Columns.Contains(text))
							{
								this.oO_o0oO0O.oO..DataBindings.Add("Value", OO_00oOO.Vars.VariableTable, text);
								this.oO_o0oO0O.oO..DataType = OO_00oOO.Vars.VariableTable.Columns[text].DataType;
								return;
							}
						}
						else
						{
							Binding binding = OooOOoOOo.oooOoo.Oo.("Value", value);
							if (binding != null)
							{
								this.oO_o0oO0O.oO..DataBindings.Add(binding);
								if (this.oO_o0oO0O.oO..DataBindings.Count > 0)
								{
									int num = value.LastIndexOf('.');
									string a_ = value.Substring(0, num);
									string name = value.Substring(num + 1);
									this.oO_o0oO0O.oO..DataType = OO_00oOO.Tables[a_].DataTable.BaseTable.Columns[name].DataType;
								}
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// 是否自动调整大小
		/// </summary>
		// Token: 0x17001461 RID: 5217
		// (get) Token: 0x0600582D RID: 22573 RVA: 0x0025E711 File Offset: 0x0025C911
		// (set) Token: 0x0600582E RID: 22574 RVA: 0x0025E720 File Offset: 0x0025C920
		public bool AutoSize
		{
			get
			{
				return this.oO_o0oO0O.oO..AutoSize;
			}
			set
			{
				int width = this.oO_o0oO0O.oO..Width;
				int height = this.oO_o0oO0O.oO..Height;
				this.oO_o0oO0O.oO..AutoSize = value;
				this.oO_o0oO0O.oO..Width = width;
				this.oO_o0oO0O.oO..Height = height;
			}
		}

		/// <summary>
		/// 宽度
		/// </summary>
		// Token: 0x17001462 RID: 5218
		// (get) Token: 0x0600582F RID: 22575 RVA: 0x0025E769 File Offset: 0x0025C969
		// (set) Token: 0x06005830 RID: 22576 RVA: 0x0025E776 File Offset: 0x0025C976
		public override int Width
		{
			get
			{
				return this.oO_o0oO0O.oO..Width;
			}
			set
			{
				this.oO_o0oO0O.oO..Width = value;
			}
		}

		/// <summary>
		/// 高度
		/// </summary>
		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06005831 RID: 22577 RVA: 0x0025E784 File Offset: 0x0025C984
		// (set) Token: 0x06005832 RID: 22578 RVA: 0x0025E791 File Offset: 0x0025C991
		public override int Height
		{
			get
			{
				return this.oO_o0oO0O.oO..Height;
			}
			set
			{
				this.oO_o0oO0O.oO..Height = value;
			}
		}

		/// <summary>
		/// 边框样式
		/// </summary>
		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06005833 RID: 22579 RVA: 0x0025E79F File Offset: 0x0025C99F
		// (set) Token: 0x06005834 RID: 22580 RVA: 0x0025E7AC File Offset: 0x0025C9AC
		[o_00__("3096")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.oO_o0oO0O.oO..BorderStyle;
			}
			set
			{
				if (this.oO_o0oO0O.oO..VisualStyleBaseStyle != VisualStyle.Office2010Blue)
				{
					Main.O0.oOO00..O.O_____00.(new object[]
					{
						this.oO_o0oO0O.oO.
					});
					this.oO_o0oO0O.oO..VisualStyleBaseStyle = VisualStyle.Office2007Blue;
				}
				this.oO_o0oO0O.oO..BorderStyle = value;
			}
		}

		/// <summary>
		/// 边框颜色
		/// </summary>
		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06005835 RID: 22581 RVA: 0x0025E7F8 File Offset: 0x0025C9F8
		// (set) Token: 0x06005836 RID: 22582 RVA: 0x0025E808 File Offset: 0x0025CA08
		[o_00__("3095")]
		public Color BorderColor
		{
			get
			{
				return this.oO_o0oO0O.oO..BorderColor;
			}
			set
			{
				if (this.oO_o0oO0O.oO..VisualStyleBaseStyle != VisualStyle.Office2010Blue)
				{
					Main.O0.oOO00..O.O_____00.(new object[]
					{
						this.oO_o0oO0O.oO.
					});
					this.oO_o0oO0O.oO..VisualStyleBaseStyle = VisualStyle.Office2010Blue;
				}
				this.oO_o0oO0O.oO..BorderColor = value;
			}
		}

		/// <summary>
		/// 文本对其方式
		/// </summary>
		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06005837 RID: 22583 RVA: 0x0025E854 File Offset: 0x0025CA54
		// (set) Token: 0x06005838 RID: 22584 RVA: 0x0025E861 File Offset: 0x0025CA61
		[o_00__("1859")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.oO_o0oO0O.oO..TextAlign;
			}
			set
			{
				this.oO_o0oO0O.oO..TextAlign = value;
			}
		}

		/// <summary>
		/// 格式符号
		/// </summary>
		// Token: 0x17001467 RID: 5223
		// (get) Token: 0x06005839 RID: 22585 RVA: 0x0025E86F File Offset: 0x0025CA6F
		// (set) Token: 0x0600583A RID: 22586 RVA: 0x0025E87C File Offset: 0x0025CA7C
		[o_00__("3099")]
		public string FormatString
		{
			get
			{
				return this.oO_o0oO0O.oO..CustomFormat;
			}
			set
			{
				this.oO_o0oO0O.oO..CustomFormat = value;
				if (Operators.CompareString(value, "", true) > 0)
				{
					this.oO_o0oO0O.oO..FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				this.oO_o0oO0O.oO..FormatType = FormatTypeEnum.DefaultFormat;
			}
		}

		// Token: 0x0600583B RID: 22587 RVA: 0x0025E8B2 File Offset: 0x0025CAB2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetindField(string Field)
		{
			this.BindingField = Field;
		}

		// Token: 0x0400230A RID: 8970
		private oOoOO_0o_O0 <<EMPTY_NAME>>;
	}
}
