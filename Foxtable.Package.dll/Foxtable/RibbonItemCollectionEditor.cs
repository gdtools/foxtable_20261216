using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004BB RID: 1211
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonItemCollectionEditor : UITypeEditor
	{
		// Token: 0x06004E85 RID: 20101 RVA: 0x00208FC4 File Offset: 0x002071C4
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			UITypeEditorEditStyle result;
			if (context != null && context.Instance != null)
			{
				result = UITypeEditorEditStyle.Modal;
			}
			else
			{
				result = base.GetEditStyle(context);
			}
			return result;
		}

		// Token: 0x06004E86 RID: 20102 RVA: 0x00208FEC File Offset: 0x002071EC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			object result;
			if (context == null || context.Instance == null || provider == null)
			{
				result = value;
			}
			else
			{
				this.o.0o0O0. = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				Form form = Form.ActiveForm;
				if (form != null && !(form is O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000) && !(form is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000))
				{
					form = null;
				}
				if (this.o.0o0O0. == null)
				{
					result = value;
				}
				else
				{
					if (context.Instance is ContextMenuCollection)
					{
						this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(null, RibbonPaneEnum.Right, form);
						this.o.0o0O0..Text = this.o.0o0O0..Text + " - 快捷菜单";
					}
					else if (context.Instance is RibbonTabCollection)
					{
						this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(null, RibbonPaneEnum.Left, form);
						this.o.0o0O0..Text = this.o.0o0O0..Text + " - 功能区";
					}
					else if (context.Instance is RibbonTopTabCollection)
					{
						this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(null, RibbonPaneEnum.Bottom, form);
						this.o.0o0O0..Text = this.o.0o0O0..Text + " - 功能区组";
					}
					else
					{
						DataRow dataRow = ((RibbonBase)((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.()).DataRow;
						RibbonItemTypeEnum ribbonItemTypeEnum = (RibbonItemTypeEnum)Conversions.ToInteger(dataRow["Type"]);
						if (ribbonItemTypeEnum <= RibbonItemTypeEnum.ComboBox)
						{
							if (ribbonItemTypeEnum != RibbonItemTypeEnum.ApplicationMenu)
							{
								if (ribbonItemTypeEnum != RibbonItemTypeEnum.ComboBox)
								{
									goto IL_27D;
								}
							}
							else
							{
								string name = context.PropertyDescriptor.Name;
								if (Operators.CompareString(name, "Items", true) == 0)
								{
									this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Left, form);
									goto IL_28B;
								}
								if (Operators.CompareString(name, "RightPaneItems", true) == 0)
								{
									this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Right, form);
									goto IL_28B;
								}
								if (Operators.CompareString(name, "BottomPaneItems", true) == 0)
								{
									this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Bottom, form);
									goto IL_28B;
								}
								goto IL_28B;
							}
						}
						else if (ribbonItemTypeEnum != RibbonItemTypeEnum.FontComboBox)
						{
							if (ribbonItemTypeEnum != RibbonItemTypeEnum.Gallery)
							{
								goto IL_27D;
							}
							string name2 = context.PropertyDescriptor.Name;
							if (Operators.CompareString(name2, "Items", true) == 0)
							{
								this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Right, form);
								goto IL_28B;
							}
							if (Operators.CompareString(name2, "MenuItems", true) == 0)
							{
								this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Left, form);
								goto IL_28B;
							}
							goto IL_28B;
						}
						string name3 = context.PropertyDescriptor.Name;
						if (Operators.CompareString(name3, "Items", true) == 0)
						{
							this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Left, form);
							goto IL_28B;
						}
						if (Operators.CompareString(name3, "MenuItems", true) == 0)
						{
							this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Right, form);
							goto IL_28B;
						}
						goto IL_28B;
						IL_27D:
						this.o.0o0O0. = new O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000(dataRow, RibbonPaneEnum.Left, form);
						IL_28B:
						this.o.0o0O0..Text = string.Concat(new string[]
						{
							this.o.0o0O0..Text,
							" - ",
							((RibbonBase)((Oo0000O_oO0)context.Instance).oOo0.0_O_oo_.()).Name,
							" - ",
							context.PropertyDescriptor.DisplayName
						});
					}
					if (form != null)
					{
						if (form is O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)
						{
							((O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)form).OO_O__o.O. = this.o.0o0O0.;
						}
						else if (form is O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)
						{
							((O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000)form).oOo0O.OO. = this.o.0o0O0.;
						}
					}
					this.o.0o0O0..Owner = Main.O0.oOO00.;
					this.o.0o0O0..ShowDialog();
					result = RuntimeHelpers.GetObjectValue(value);
					if (this.o.0o0O0. != null && !this.o.0o0O0..OO_oO.0o00_oO0.)
					{
						this.o.0o0O0..Dispose();
						this.o.0o0O0. = null;
					}
				}
			}
			return result;
		}

		// Token: 0x04002083 RID: 8323
		private IWindowsFormsEditorService <<EMPTY_NAME>>;

		// Token: 0x04002084 RID: 8324
		private O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 <<EMPTY_NAME>>;
	}
}
