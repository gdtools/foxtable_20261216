using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using C1.C1Preview;
using C1.Win.C1Chart;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1GanttView;
using C1.Win.C1Gauge;
using C1.Win.C1Input;
using C1.Win.C1Sizer;
using C1.Win.FlexViewer;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Web.WebView2.Core;
using MSScriptControl;
using o0_0Oo_0O.0o_O;

namespace Foxtable.WinForm
{
	// Token: 0x020003B5 RID: 949
	[o_00__("0703")]
	[ComVisible(true)]
	public class Form
	{
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x0019B3DE File Offset: 0x001995DE
		// (set) Token: 0x06003BD9 RID: 15321 RVA: 0x0019B3E8 File Offset: 0x001995E8
		internal virtual FormPanel Pane
		{
			[CompilerGenerated]
			get
			{
				return this.O_0_.o_0OO_oO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.o_00o0O0._O__O.);
				EventHandler value3 = new EventHandler(this.O00_.OO__0.);
				FormPanel o_0_.o_0OO_oO. = this.O_0_.o_0OO_oO.;
				if (o_0_.o_0OO_oO. != null)
				{
					o_0_.o_0OO_oO..ParentChanged -= value2;
					o_0_.o_0OO_oO..SizeChanged -= value3;
				}
				this.O_0_.o_0OO_oO. = value;
				o_0_.o_0OO_oO. = this.O_0_.o_0OO_oO.;
				if (o_0_.o_0OO_oO. != null)
				{
					o_0_.o_0OO_oO..ParentChanged += value2;
					o_0_.o_0OO_oO..SizeChanged += value3;
				}
			}
		}

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x0019B446 File Offset: 0x00199646
		// (set) Token: 0x06003BDB RID: 15323 RVA: 0x0019B450 File Offset: 0x00199650
		private virtual System.Windows.Forms.Timer Timer
		{
			[CompilerGenerated]
			get
			{
				return this.o_oOOo0.O.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Oo_o.O0OoO0_o.);
				System.Windows.Forms.Timer timer = this.o_oOOo0.O.;
				if (timer != null)
				{
					timer.Tick -= value2;
				}
				this.o_oOOo0.O. = value;
				timer = this.o_oOOo0.O.;
				if (timer != null)
				{
					timer.Tick += value2;
				}
			}
		}

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06003BDC RID: 15324 RVA: 0x0019B493 File Offset: 0x00199693
		// (set) Token: 0x06003BDD RID: 15325 RVA: 0x0019B49C File Offset: 0x0019969C
		private virtual C1SizerLight sizer
		{
			[CompilerGenerated]
			get
			{
				return this.O_0_.o_0OO_oO.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				C1SizerLightEventHandler value2 = new C1SizerLightEventHandler(this.O_oO0.o.);
				C1SizerLightEventHandler value3 = new C1SizerLightEventHandler(this.o0.o_0O_.);
				C1SizerLight o_0_.o_0OO_oO. = this.O_0_.o_0OO_oO.;
				if (o_0_.o_0OO_oO. != null)
				{
					o_0_.o_0OO_oO..ResizingControl -= value2;
					o_0_.o_0OO_oO..ResizingFont -= value3;
				}
				this.O_0_.o_0OO_oO. = value;
				o_0_.o_0OO_oO. = this.O_0_.o_0OO_oO.;
				if (o_0_.o_0OO_oO. != null)
				{
					o_0_.o_0OO_oO..ResizingControl += value2;
					o_0_.o_0OO_oO..ResizingFont += value3;
				}
			}
		}

		// Token: 0x06003BDE RID: 15326 RVA: 0x0019B4FC File Offset: 0x001996FC
		public Form(DataRow A_0, bool A_1)
		{
			this.o_oOOo0.O. = true;
			this.o_oOOo0.O. = FormStartPosition.CenterScreen;
			this.oOo.___0. = true;
			this.oO.0o_O__0. = true;
			this.o0o0.oo_0o. = true;
			this.OO0_.Oo0oo. = true;
			this.O_0_.o_0OO_oO. = new PrintPageProperty();
			this.OO_0ooO0.0O_O_. = false;
			this.o_oOOo0.O. = new Dictionary<Control, string>();
			this.o_oOOo0.O. = TabAlignment.Bottom;
			this.O0_o_O.oOo. = new Dictionary<string, ToolStrip>();
			this.o.__0_O. = null;
			this.o0O_0O0._o. = true;
			this.PrintAutoMoveByLine = true;
			this.PrintAutoMoveByTable = true;
			this.o0.OOoO_oo. = "(default)";
			this.oOOo0OOO_o_.O0. = A_0;
			this.o.oOoOOoO_. = A_1;
		}

		// Token: 0x06003BDF RID: 15327 RVA: 0x0019B5A0 File Offset: 0x001997A0
		internal static object <<EMPTY_NAME>>(string A_0)
		{
			if (Form.O_0_.o_0OO_oO. == null)
			{
				Form.O_0_.o_0OO_oO. = new ScriptControlClass();
				Form.O_0_.o_0OO_oO..Language = "VBScript";
				string code = o__Oo__OOO0_.oo00__O0_._oO.(Foxtable.My.Resources.a.oO__o._o_oO_O.(), "vb", "net");
				Form.O_0_.o_0OO_oO..AddCode(code);
			}
			return Form.O_0_.o_0OO_oO..Eval(A_0);
		}

		// Token: 0x06003BE0 RID: 15328 RVA: 0x0019B5F8 File Offset: 0x001997F8
		internal void <<EMPTY_NAME>>()
		{
			this.O0_o_O.oOo. = O00O0_oo_.ooOo.O.;
			this.Pane = new FormPanel();
			this.Pane.Name = this.Name;
			this.Pane.ParentChanged += this.o0OOoo._.;
			if (!this.oOOo0OOO_o_.O0..IsNull("Property"))
			{
				this.DockArea = DockAreaEnum.右;
				O__OO0__O.oO_OO0.OOoOO.(this, Conversions.ToString(this.oOOo0OOO_o_.O0.["Property"]), '\v');
			}
			this.oo_.Ooo0. = new ControlCollection(this, this.Pane.Controls);
			this.ooO0O_O.0o.(this.Pane.Controls, this.oOOo0OOO_o_.O0., -1);
			this.o0oo_O._o.();
			if (this.o.oOoOOoO_.)
			{
				OO_00oOO.Forms.Oo_o._0Oo. = this;
			}
		}

		// Token: 0x06003BE1 RID: 15329 RVA: 0x0019B6C4 File Offset: 0x001998C4
		internal Assembly <<EMPTY_NAME>>(bool A_0)
		{
			string text = Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			string text2 = string.Concat(new string[]
			{
				OO_00oOO.ProjectPath,
				"Bin\\",
				OooOOo.ooo_O.0.(""),
				".Form.",
				text,
				".dll"
			});
			Assembly result;
			if (OO_00oOO.FileSys.FileExists(text2))
			{
				result = Assembly.Load(File.ReadAllBytes(text2));
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06003BE2 RID: 15330 RVA: 0x0019B742 File Offset: 0x00199942
		// (set) Token: 0x06003BE3 RID: 15331 RVA: 0x0019B74F File Offset: 0x0019994F
		internal OO_o PrintSettings
		{
			get
			{
				return this.Pane.PrintPropExtender1;
			}
			private set
			{
				this.Pane.PrintPropExtender1 = value;
			}
		}

		// Token: 0x06003BE4 RID: 15332 RVA: 0x0019B760 File Offset: 0x00199960
		private void <<EMPTY_NAME>>(Control.ControlCollection A_0, DataRow A_1, int A_2)
		{
			int num;
			int num6;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				foreach (DataRow dataRow in A_1.GetChildRows("Component"))
				{
					IL_23:
					num2 = 3;
					ControlTypeEnum controlTypeEnum = (ControlTypeEnum)Conversions.ToInteger(dataRow["Type"]);
					IL_38:
					num2 = 4;
					Table table = null;
					IL_3D:
					num2 = 5;
					if (A_2 < 0 || Conversions.ToInteger(dataRow["Page"]) == A_2)
					{
						IL_5A:
						num2 = 7;
						Control control;
						Control control2;
						switch (controlTypeEnum)
						{
						case ControlTypeEnum.Label:
							IL_174:
							num2 = 15;
							control = new oOoOO_0o_O0();
							IL_17E:
							num2 = 16;
							((System.Windows.Forms.Label)control).AutoSize = true;
							IL_18E:
							num2 = 17;
							control2 = new Foxtable.WinForm.Label((oOoOO_0o_O0)control);
							break;
						case ControlTypeEnum.TextBox:
							IL_25A:
							num2 = 36;
							control = new Ooo_0ooo_();
							IL_264:
							num2 = 37;
							((Ooo_0ooo_)control).DataType = typeof(string);
							IL_27D:
							num2 = 38;
							control2 = new TextBox((Ooo_0ooo_)control);
							break;
						case ControlTypeEnum.Button:
							IL_229:
							num2 = 32;
							control = new O_o0____O();
							IL_233:
							num2 = 33;
							((Button)control).ImageAlign = ContentAlignment.MiddleLeft;
							IL_244:
							num2 = 34;
							control2 = new Button((C1Button)control);
							break;
						case ControlTypeEnum.CheckBox:
							IL_37C:
							num2 = 60;
							control = new CustomCheckBox();
							IL_386:
							num2 = 61;
							control2 = new CheckBox((CustomCheckBox)control);
							break;
						case ControlTypeEnum.RadioButton:
							IL_39C:
							num2 = 63;
							control = new O0o0oOooOo_();
							IL_3A6:
							num2 = 64;
							control2 = new RadioButton((O0o0oOooOo_)control);
							break;
						case ControlTypeEnum.ComboBox:
							IL_2CC:
							num2 = 44;
							control = new oo00o0o_00O();
							IL_2D6:
							num2 = 45;
							control2 = new ComboBox((oo00o0o_00O)control);
							break;
						case ControlTypeEnum.NumericComboBox:
							IL_3BC:
							num2 = 66;
							control = new ooOo_();
							IL_3C6:
							num2 = 67;
							control2 = new NumericComboBox((ooOo_)control);
							break;
						case ControlTypeEnum.TopicBar:
							IL_134:
							num2 = 9;
							control = new Oooo0o___();
							IL_13E:
							num2 = 10;
							control2 = new TopicBar((Oooo0o___)control);
							break;
						case ControlTypeEnum.DateTimePicker:
							IL_3DC:
							num2 = 69;
							control = new o0O0o0Oo();
							IL_3E6:
							num2 = 70;
							control2 = new DateTimePicker((o0O0o0Oo)control);
							break;
						case ControlTypeEnum.ListBox:
							IL_32C:
							num2 = 53;
							control = new CustomListBox();
							IL_336:
							num2 = 54;
							control2 = new ListBox((CustomListBox)control);
							break;
						case ControlTypeEnum.CheckedListBox:
							IL_34C:
							num2 = 56;
							control = new CustomCheckedListBox();
							IL_356:
							num2 = 57;
							((CustomCheckedListBox)control).CheckOnClick = true;
							IL_366:
							num2 = 58;
							control2 = new CheckedListBox((CustomCheckedListBox)control);
							break;
						case ControlTypeEnum.GroupBox:
							IL_3FC:
							num2 = 72;
							control = new oooo0o0__O();
							IL_406:
							num2 = 73;
							control2 = new GroupBox((GroupBox)control);
							break;
						case ControlTypeEnum.Panel:
							IL_41C:
							num2 = 75;
							control = new O0O();
							IL_426:
							num2 = 76;
							control2 = new Panel((Panel)control);
							break;
						case ControlTypeEnum.SplitContainer:
							IL_45D:
							num2 = 81;
							control = new SplitContainer();
							IL_467:
							num2 = 82;
							((SplitContainer)control).FixedPanel = FixedPanel.Panel1;
							IL_477:
							num2 = 83;
							control2 = new SplitContainer((SplitContainer)control);
							break;
						case ControlTypeEnum.PictureBox:
							IL_43C:
							num2 = 78;
							control = new CustomPictureBox(this);
							IL_447:
							num2 = 79;
							control2 = new PictureBox((CustomPictureBox)control);
							break;
						case ControlTypeEnum.TabControl:
							IL_48D:
							num2 = 85;
							control = new o0OooOO00_OO_();
							IL_497:
							num2 = 86;
							control2 = new TabControl((C1DockingTab)control);
							break;
						case ControlTypeEnum.TreeView:
							IL_4AD:
							num2 = 88;
							control = new Oo_ooO0O();
							IL_4B7:
							num2 = 89;
							control2 = new TreeView((TreeView)control);
							break;
						case ControlTypeEnum.ProgressBar:
							IL_54D:
							num2 = 103;
							control = new OO_O();
							IL_557:
							num2 = 104;
							control2 = new ProgressBar((OO_O)control);
							break;
						case ControlTypeEnum.Chart:
							IL_E7A:
							num2 = 242;
							control = new C1Chart();
							IL_E87:
							num2 = 243;
							control2 = new Chart((C1Chart)control);
							IL_E9B:
							num2 = 244;
							((Chart)control2).oo0.00o.();
							break;
						case ControlTypeEnum.PictureViewer:
							IL_64D:
							num2 = 127;
							control = new PictureViewer();
							IL_657:
							num2 = 128;
							control2 = new PictureViewer((PictureViewer)control);
							break;
						case ControlTypeEnum.FileManager:
							IL_62D:
							num2 = 124;
							control = new FileManager();
							IL_637:
							num2 = 125;
							control2 = new FileManager((FileManager)control);
							break;
						case ControlTypeEnum.ColorLabel:
							IL_209:
							num2 = 29;
							control = new CustomColorLabel();
							IL_213:
							num2 = 30;
							control2 = new ColorLabel((CustomColorLabel)control);
							break;
						case ControlTypeEnum.CheckedComboBox:
							IL_2EC:
							num2 = 47;
							control = new O_0Oo_00o();
							IL_2F6:
							num2 = 48;
							control2 = new CheckedComboBox((O_0Oo_00o)control);
							break;
						case ControlTypeEnum.NavBar:
							IL_154:
							num2 = 12;
							control = new oo_0oo00_();
							IL_15E:
							num2 = 13;
							control2 = new NavBar((oo_0oo00_)control);
							break;
						case ControlTypeEnum.DataList:
						case ControlTypeEnum.QRCode1:
						case ControlTypeEnum.FullPath:
							goto IL_1CE7;
						case ControlTypeEnum.WebBrowser:
							IL_58D:
							num2 = 109;
							control = new O00_o0();
							IL_597:
							num2 = 110;
							control2 = new WebBrowser((O00_o0)control);
							break;
						case ControlTypeEnum.Painter:
							IL_5AD:
							num2 = 112;
							control = new Oo0oO();
							IL_5B7:
							num2 = 113;
							control2 = new Painter((Oo0oO)control);
							break;
						case ControlTypeEnum.Line:
							IL_1E9:
							num2 = 26;
							control = new LineControl();
							IL_1F3:
							num2 = 27;
							control2 = new Line((LineControl)control);
							break;
						case ControlTypeEnum.BarCode:
							IL_60D:
							num2 = 121;
							control = new O_00_0();
							IL_617:
							num2 = 122;
							control2 = new BarCode((O_00_0)control);
							break;
						case ControlTypeEnum.DropDownBox:
							IL_30C:
							num2 = 50;
							control = new OoOO_O__oo();
							IL_316:
							num2 = 51;
							control2 = new DropDownBox((OoOO_O__oo)control);
							break;
						case ControlTypeEnum.Calendar:
						{
							IL_1A4:
							num2 = 19;
							control = new MonthCalendar();
							IL_1AE:
							num2 = 20;
							MonthCalendar monthCalendar = (MonthCalendar)control;
							IL_1BA:
							num2 = 21;
							monthCalendar.FirstDayOfWeek = Day.Monday;
							IL_1C5:
							num2 = 22;
							monthCalendar.MaxSelectionCount = 1;
							IL_1D0:
							monthCalendar = null;
							IL_1D3:
							num2 = 24;
							control2 = new Calendar((MonthCalendar)control);
							break;
						}
						case ControlTypeEnum.TrackBar:
							IL_56D:
							num2 = 106;
							control = new O0_00_OO();
							IL_577:
							num2 = 107;
							control2 = new TrackBar((O0_00_OO)control);
							break;
						case ControlTypeEnum.RecordGrid:
							IL_670:
							num2 = 130;
							control = new O0_OooO_o__();
							IL_67D:
							num2 = 131;
							control2 = new RecordGrid((O0_OooO_o__)control);
							break;
						case ControlTypeEnum.TimeSpanBox:
							IL_293:
							num2 = 40;
							control = new o0_0();
							IL_29D:
							num2 = 41;
							((o0_0)control).DataType = typeof(string);
							IL_2B6:
							num2 = 42;
							control2 = new TimeSpanBox((o0_0)control);
							break;
						case ControlTypeEnum.ListView:
							IL_F1C:
							num2 = 255;
							control = new O0o__o_0O_();
							IL_F29:
							num2 = 256;
							control2 = new ListView((O0o__o_0O_)control);
							break;
						case ControlTypeEnum.FilterTree:
							IL_4CD:
							num2 = 91;
							control = new o_0O0O_o_();
							IL_4D7:
							num2 = 92;
							control2 = new FilterTree((o_0O0O_o_)control);
							break;
						case ControlTypeEnum.LoadTree:
							IL_4ED:
							num2 = 94;
							control = new O_oooO_ooOO();
							IL_4F7:
							num2 = 95;
							control2 = new LoadTree((O_oooO_ooOO)control);
							break;
						case ControlTypeEnum.InlineTree:
							IL_50D:
							num2 = 97;
							control = new o__OO__O0_ooO();
							IL_517:
							num2 = 98;
							control2 = new InlineTree((o__OO__O0_ooO)control);
							break;
						case ControlTypeEnum.LayersTree:
							IL_52D:
							num2 = 100;
							control = new O00_0o0();
							IL_537:
							num2 = 101;
							control2 = new LayersTree((O00_0o0)control);
							break;
						case ControlTypeEnum.FontPicker:
							IL_6BC:
							num2 = 136;
							control = new o00();
							IL_6C9:
							num2 = 137;
							control2 = new FontPicker((o00)control);
							break;
						case ControlTypeEnum.ColorPicker:
							IL_696:
							num2 = 133;
							control = new o_O00O____o0_();
							IL_6A3:
							num2 = 134;
							control2 = new ColorPicker((o_O00O____o0_)control);
							break;
						case ControlTypeEnum.Gauges:
							IL_EB2:
							num2 = 246;
							control = new oO0O();
							IL_EBF:
							num2 = 247;
							control2 = new Gauges((oO0O)control);
							break;
						case ControlTypeEnum.GanttView:
							IL_ED5:
							num2 = 249;
							control = new GanttView(false);
							IL_EE3:
							num2 = 250;
							control2 = new GanttView((GanttView)control);
							break;
						case ControlTypeEnum.PDFViewer:
							IL_5CD:
							num2 = 115;
							control = new C1FlexViewer();
							IL_5D7:
							num2 = 116;
							control2 = new PDFViewer((C1FlexViewer)control);
							break;
						case ControlTypeEnum.Map:
							IL_EF9:
							num2 = 252;
							control = new GeoMap();
							IL_F06:
							num2 = 253;
							control2 = new Map((GeoMap)control);
							break;
						case ControlTypeEnum.WebViewer:
							IL_5ED:
							num2 = 118;
							control = new WebViewer();
							IL_5F7:
							num2 = 119;
							control2 = new WebViewer((WebViewer)control);
							break;
						default:
						{
							if (controlTypeEnum != ControlTypeEnum.Table)
							{
								goto IL_1CE7;
							}
							IL_6E2:
							num2 = 139;
							TempBindingTable tempBindingTable = oooO0.O_0.Oo_00.(dataRow);
							IL_6F1:
							num2 = 140;
							string text = tempBindingTable.RelationTable;
							IL_700:
							num2 = 141;
							bool isCopy = tempBindingTable.IsCopy;
							IL_70F:
							num2 = 142;
							if (tempBindingTable.TableType == TableTypeEnum.Normal)
							{
								IL_721:
								num2 = 143;
								if (!OO_00oOO.Tables.get_Contains(text))
								{
									IL_738:
									num2 = 144;
									DataTable dataTable = this.OO.OO0oooo0.();
									IL_746:
									num2 = 145;
									dataTable.TableName = this.Name + "_" + dataRow["Name"].ToString();
									IL_774:
									num2 = 146;
									O00O0_oo_.o0._OO.().Tables.Add(dataTable);
									IL_78B:
									num2 = 147;
									OO_00oOO.DataTables.oO._Oo.(new DataTable(dataTable, null, null, null, O00O0_oo_.O_._0o_Oo0.()));
									IL_7AA:
									num2 = 148;
									OO_00oOO.DataTables[dataTable.TableName].Oo0O._.();
									IL_7C6:
									num2 = 149;
									OO_00oOO.DataTables[dataTable.TableName].AddByCode = true;
									IL_7E3:
									num2 = 150;
									OOOoO__0_o0 a_ = new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), dataTable);
									IL_7F7:
									num2 = 151;
									Table table2 = new Table(a_);
									IL_806:
									num2 = 152;
									table2.TableType = TableTypeEnum.SQLQuery;
									IL_814:
									num2 = 153;
									control = table2.foxGrid;
									IL_823:
									num2 = 154;
									control2 = new Table(table2.foxGrid);
									IL_837:
									num2 = 155;
									table = table2;
									IL_841:
									num2 = 156;
									OO_00oOO.Tables.ooo__Oo.OOO.(table2);
								}
								else
								{
									IL_858:
									num2 = 158;
									if (isCopy)
									{
										IL_865:
										num2 = 159;
										if (text.IndexOf(".") > 0)
										{
											IL_87A:
											num2 = 160;
											text = text.Substring(text.LastIndexOf(".") + 1);
										}
										IL_897:
										num2 = 161;
										OOOoO__0_o0 a_2 = new OOOoO__0_o0(O00O0_oo_.o0._OO.().Tables[text], this.Name + "_" + dataRow["Name"].ToString());
										IL_8D6:
										num2 = 162;
										Table table3 = new Table(a_2);
										IL_8E5:
										num2 = 163;
										control = table3.foxGrid;
										IL_8F4:
										num2 = 164;
										control2 = new Table(table3.foxGrid);
										IL_908:
										num2 = 165;
										table = table3;
										IL_912:
										num2 = 166;
										OO_00oOO.Tables.ooo__Oo.OOO.(table3);
										IL_924:
										num2 = 167;
										IEnumerator enumerator = ((IEnumerable)OO_00oOO.Tables[text].foxGrid.Styles).GetEnumerator();
										while (enumerator.MoveNext())
										{
											object obj = enumerator.Current;
											CellStyle cellStyle = (CellStyle)obj;
											IL_957:
											num2 = 168;
											if (!table3.foxGrid.Styles.Contains(cellStyle.Name))
											{
												IL_977:
												num2 = 169;
												table3.foxGrid.Styles.Add(cellStyle.Name, cellStyle);
											}
											else
											{
												IL_99A:
												num2 = 171;
												table3.foxGrid.Styles[cellStyle.Name].MergeWith(cellStyle);
											}
											IL_9BF:
											num2 = 172;
										}
										IL_9D1:
										num2 = 173;
										if (enumerator is IDisposable)
										{
											(enumerator as IDisposable).Dispose();
										}
									}
									else
									{
										IL_9F4:
										num2 = 175;
										table = OO_00oOO.Tables[text];
										IL_A08:
										num2 = 176;
										control = OO_00oOO.Tables[text].foxGrid;
										IL_A21:
										num2 = 177;
										control2 = new Table(OO_00oOO.Tables[text].foxGrid);
										IL_A3F:
										num2 = 178;
										if (table.IsRelation)
										{
											IL_A51:
											num2 = 179;
											Control parent = control.Parent;
											for (;;)
											{
												IL_AA8:
												num2 = 181;
												if (parent == null)
												{
													goto Block_6;
												}
												IL_A62:
												num2 = 182;
												if (!(parent is FormPanel))
												{
													IL_A71:
													num2 = 184;
													if (parent is O0_0_oO0)
													{
														break;
													}
												}
												IL_A99:
												num2 = 187;
												parent = parent.Parent;
											}
											IL_A80:
											num2 = 185;
											((O0_0_oO0)parent).O_Oo____.o__.(control);
											Block_6:;
										}
									}
								}
							}
							else
							{
								IL_AB7:
								num2 = 190;
								OleDbConnection oleDbConnection = null;
								IL_AC0:
								num2 = 191;
								OO00OOO oo00OOO = null;
								IL_AC9:
								num2 = 192;
								HttpClient httpClient = null;
								IL_AD2:
								num2 = 193;
								string a_3 = "";
								IL_ADF:
								num2 = 194;
								text = this.Name + "_" + dataRow["Name"].ToString();
								IL_B08:
								num2 = 195;
								if (Operators.CompareString(tempBindingTable.Connection, "", true) > 0)
								{
									IL_B23:
									num2 = 196;
									if (O00O0_oo_.O.o0o_.().ContainsKey(tempBindingTable.Connection))
									{
										IL_B3C:
										num2 = 197;
										oleDbConnection = O00O0_oo_.O.o0o_.()[tempBindingTable.Connection];
									}
									else
									{
										IL_B57:
										num2 = 199;
										if (O00O0_oo_.oo___O0OO.0.().ContainsKey(tempBindingTable.Connection))
										{
											IL_B70:
											num2 = 200;
											oo00OOO = O00O0_oo_.oo___O0OO.0.()[tempBindingTable.Connection];
										}
									}
								}
								else
								{
									IL_B8B:
									num2 = 202;
									oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
								}
								IL_B98:
								num2 = 203;
								if ((oleDbConnection == null & oo00OOO == null) || Operators.CompareString(tempBindingTable.SelectString, "", true) == 0)
								{
									IL_BC2:
									num2 = 204;
									DataTable dataTable2 = this.OO.OO0oooo0.();
									IL_BD0:
									num2 = 205;
									dataTable2.TableName = text;
									IL_BDF:
									num2 = 206;
									O00O0_oo_.o0._OO.().Tables.Add(dataTable2);
									IL_BF6:
									num2 = 207;
									OO_00oOO.DataTables.oO._Oo.(new DataTable(dataTable2, null, null, null, O00O0_oo_.O_._0o_Oo0.()));
									IL_C15:
									num2 = 208;
									OO_00oOO.DataTables[text].Oo0O._.();
									IL_C2C:
									num2 = 209;
									OO_00oOO.DataTables[text].AddByCode = true;
									IL_C44:
									num2 = 210;
									OOOoO__0_o0 a_4 = new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), dataTable2);
									IL_C58:
									num2 = 211;
									Table table4 = new Table(a_4);
									IL_C67:
									num2 = 212;
									table4.TableType = TableTypeEnum.SQLQuery;
									IL_C75:
									num2 = 213;
									control = table4.foxGrid;
									IL_C84:
									num2 = 214;
									control2 = new Table(table4.foxGrid);
									IL_C98:
									num2 = 215;
									table = table4;
									IL_CA2:
									num2 = 216;
									OO_00oOO.Tables.ooo__Oo.OOO.(table4);
								}
								else
								{
									IL_CB9:
									num2 = 218;
									if (tempBindingTable.TableType == TableTypeEnum.SQLTable)
									{
										IL_CC9:
										num2 = 219;
										a_3 = "?";
									}
									IL_CD6:
									num2 = 220;
									string text2;
									if (oleDbConnection != null)
									{
										IL_CE0:
										num2 = 221;
										text2 = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, tempBindingTable.SelectString, false);
									}
									else
									{
										IL_CFC:
										num2 = 223;
										text2 = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., tempBindingTable.SelectString, false);
										IL_D18:
										num2 = 224;
										httpClient = oo00OOO.o_.O0O_O0o0.();
										IL_D27:
										num2 = 225;
										httpClient.Select = text2;
										IL_D36:
										num2 = 226;
										if (tempBindingTable.TableType == TableTypeEnum.SQLTable)
										{
											IL_D46:
											num2 = 227;
											Dictionary<string, string> dictionary = httpClient.FormData;
											string key = "Action";
											int num3 = 1;
											dictionary[key] = num3.ToString();
										}
										else
										{
											IL_D69:
											num2 = 229;
											Dictionary<string, string> dictionary2 = httpClient.FormData;
											string key2 = "Action";
											int num3 = 2;
											dictionary2[key2] = num3.ToString();
										}
									}
									IL_D8A:
									num2 = 230;
									OooOOo.O0o_ooo.o.(oleDbConnection, text2, text, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, a_3, true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, tempBindingTable.Connection, httpClient);
									IL_DC3:
									num2 = 231;
									if (!OO_00oOO.DataTables.Contains(text))
									{
										goto IL_1CE7;
									}
									IL_DDA:
									num2 = 233;
									OO_00oOO.DataTables[text].Oo0O._.();
									IL_DF1:
									num2 = 234;
									OO_00oOO.DataTables[text].AddByCode = true;
									IL_E09:
									num2 = 235;
									Table table5 = new Table(O00O0_oo_.o.0_o0.()[text]);
									IL_E22:
									num2 = 236;
									table5.TableType = tempBindingTable.TableType;
									IL_E36:
									num2 = 237;
									control = table5.foxGrid;
									IL_E45:
									num2 = 238;
									control2 = new Table(table5.foxGrid);
									IL_E59:
									num2 = 239;
									table = table5;
									IL_E63:
									num2 = 240;
									OO_00oOO.Tables.ooo__Oo.OOO.(table5);
								}
							}
							break;
						}
						}
						IL_F3D:
						num2 = 260;
						control.Tag = RuntimeHelpers.GetObjectValue(dataRow["key"]);
						IL_F5B:
						num2 = 261;
						Control control3 = control;
						IL_F65:
						num2 = 262;
						control3.Font = new Font(control3.Font.Name, control3.Font.Size, control3.Font.Style);
						IL_F9B:
						control3 = null;
						IL_F9E:
						num2 = 264;
						control.ForeColor = control.ForeColor;
						IL_FB2:
						num2 = 265;
						A_0.Add(control);
						IL_FC0:
						num2 = 266;
						if (table != null)
						{
							IL_FCD:
							num2 = 267;
							table.o0000o0.00_.(true);
							IL_FDB:
							num2 = 268;
							string text3 = string.Concat(new string[]
							{
								OO_00oOO.ProjectPath,
								"Bin\\",
								OooOOo.ooo_O.0.(""),
								".Table.",
								Conversions.ToString(dataRow["Key"]),
								".dll"
							});
							IL_102F:
							num2 = 269;
							if (OO_00oOO.FileSys.FileExists(text3))
							{
								IL_1046:
								num2 = 270;
								byte[] rawAssembly = File.ReadAllBytes(text3);
								IL_1055:
								num2 = 271;
								if (table.TableType != TableTypeEnum.Normal || table.IsCopy)
								{
									IL_106D:
									num2 = 272;
									table.o_O0OO0_o.o0. = Assembly.Load(rawAssembly);
								}
								IL_1081:
								num2 = 273;
								if (table.TableType != TableTypeEnum.Normal)
								{
									IL_1090:
									num2 = 274;
									table.DataTable.O.O00_O. = Assembly.Load(rawAssembly);
									IL_10A9:
									num2 = 275;
									table.DataTable.O0O0._O0__0o.(table.DataTable.O.O00_O.);
								}
							}
						}
						IL_10C7:
						num2 = 276;
						control2.O0_.__0o. = this;
						IL_10D5:
						num2 = 277;
						control2.Printable = true;
						IL_10E3:
						num2 = 278;
						control.Dock = DockStyle.None;
						IL_10F1:
						num2 = 279;
						O__OO0__O.oO_OO0.OOoOO.(control2, Conversions.ToString(dataRow["Property"]), '\v');
						IL_1111:
						num2 = 280;
						if (control2 is PictureViewer)
						{
							IL_1123:
							num2 = 281;
							PictureViewer pictureViewer = (PictureViewer)control2;
							IL_1132:
							num2 = 282;
							if (pictureViewer.Remote && Operators.CompareString(pictureViewer.Host, "", true) > 0)
							{
								IL_115C:
								num2 = 283;
								PictureViewer pictureViewer2 = (PictureViewer)control;
								IL_116B:
								num2 = 284;
								FTPClient ftpclient = new FTPClient();
								IL_1178:
								num2 = 285;
								ftpclient.Host = pictureViewer.Host;
								IL_118C:
								num2 = 286;
								ftpclient.Account = pictureViewer.Account;
								IL_11A0:
								num2 = 287;
								ftpclient.RootDir = pictureViewer.RootDir;
								IL_11B4:
								num2 = 288;
								ftpclient.Password = pictureViewer.Password;
								IL_11C8:
								num2 = 289;
								ftpclient.UTF8 = pictureViewer.UTF8;
								IL_11DC:
								num2 = 290;
								ftpclient.Port = pictureViewer.Port;
								IL_11F0:
								num2 = 291;
								pictureViewer2.FTPclient = ftpclient;
							}
							IL_11FF:
							num2 = 292;
							if (this.o_oOOo0.O..ContainsKey(control2))
							{
								IL_1217:
								num2 = 293;
								string a_5 = this.o_oOOo0.O.[control2];
								IL_122C:
								num2 = 294;
								DataCol dataCol = OooOOoOOo.O.o__.(a_5);
								IL_123B:
								num2 = 295;
								if (dataCol != null)
								{
									IL_1245:
									num2 = 296;
									dataCol.DefaultFolder = pictureViewer.FolderName;
									IL_1259:
									num2 = 297;
									dataCol.SourceFolder = pictureViewer.SourceFolder;
									IL_126D:
									num2 = 298;
									dataCol.FileFilter = pictureViewer.FileFilter;
									IL_1281:
									num2 = 299;
									dataCol.AutoCopyAttachFile = pictureViewer.AutoCopyAttachFile;
									IL_1295:
									num2 = 300;
									dataCol.AutoDeleteAttachFile = pictureViewer.AutoDeleteAttachFile;
								}
							}
							IL_12A9:
							pictureViewer = null;
						}
						IL_12AC:
						num2 = 302;
						if (control2 is FileManager)
						{
							IL_12BE:
							num2 = 303;
							FileManager fileManager = (FileManager)control2;
							IL_12CD:
							num2 = 304;
							if (fileManager.Remote && Operators.CompareString(fileManager.Host, "", true) > 0)
							{
								IL_12F7:
								num2 = 305;
								FileManager fileManager2 = (FileManager)control;
								IL_1306:
								num2 = 306;
								FTPClient ftpclient2 = new FTPClient();
								IL_1313:
								num2 = 307;
								ftpclient2.Host = fileManager.Host;
								IL_1327:
								num2 = 308;
								ftpclient2.Account = fileManager.Account;
								IL_133B:
								num2 = 309;
								ftpclient2.RootDir = fileManager.RootDir;
								IL_134F:
								num2 = 310;
								ftpclient2.Password = fileManager.Password;
								IL_1363:
								num2 = 311;
								ftpclient2.UTF8 = fileManager.UTF8;
								IL_1377:
								num2 = 312;
								ftpclient2.Port = fileManager.Port;
								IL_138B:
								num2 = 313;
								fileManager2.FTPclient = ftpclient2;
							}
							IL_139A:
							num2 = 314;
							if (this.o_oOOo0.O..ContainsKey(control2))
							{
								IL_13B2:
								num2 = 315;
								string a_6 = this.o_oOOo0.O.[control2];
								IL_13C7:
								num2 = 316;
								DataCol dataCol2 = OooOOoOOo.O.o__.(a_6);
								IL_13D6:
								num2 = 317;
								if (dataCol2 != null)
								{
									IL_13E0:
									num2 = 318;
									dataCol2.DefaultFolder = fileManager.FolderName;
									IL_13F4:
									num2 = 319;
									dataCol2.SourceFolder = fileManager.SourceFolder;
									IL_1408:
									num2 = 320;
									dataCol2.FileFilter = fileManager.FileFilter;
									IL_141C:
									num2 = 321;
									dataCol2.AutoCopyAttachFile = fileManager.AutoCopyAttachFile;
									IL_1430:
									num2 = 322;
									dataCol2.AutoDeleteAttachFile = fileManager.AutoDeleteAttachFile;
								}
							}
							IL_1444:
							fileManager = null;
						}
						IL_1447:
						num2 = 324;
						if (control2 is PictureBox)
						{
							IL_1459:
							num2 = 325;
							PictureBox pictureBox = (PictureBox)control2;
							IL_1468:
							num2 = 326;
							if (pictureBox.Remote && Operators.CompareString(pictureBox.Host, "", true) > 0)
							{
								IL_1492:
								num2 = 327;
								CustomPictureBox customPictureBox = (CustomPictureBox)control;
								IL_14A1:
								num2 = 328;
								FTPClient ftpclient3 = new FTPClient();
								IL_14AE:
								num2 = 329;
								ftpclient3.Host = pictureBox.Host;
								IL_14C2:
								num2 = 330;
								ftpclient3.Account = pictureBox.Account;
								IL_14D6:
								num2 = 331;
								ftpclient3.Password = pictureBox.Password;
								IL_14EA:
								num2 = 332;
								ftpclient3.UTF8 = pictureBox.UTF8;
								IL_14FE:
								num2 = 333;
								ftpclient3.Port = pictureBox.Port;
								IL_1512:
								num2 = 334;
								customPictureBox.FTPClient = ftpclient3;
							}
							IL_1521:
							num2 = 335;
							if (this.o_oOOo0.O..ContainsKey(control2))
							{
								IL_1536:
								num2 = 336;
								string a_7 = this.o_oOOo0.O.[control2];
								IL_154B:
								num2 = 337;
								DataCol dataCol3 = OooOOoOOo.O.o__.(a_7);
								IL_155A:
								num2 = 338;
								if (dataCol3 != null)
								{
									IL_1564:
									num2 = 339;
									dataCol3.DefaultFolder = pictureBox.FolderName;
								}
							}
							IL_1578:
							pictureBox = null;
						}
						IL_157B:
						num2 = 341;
						this.ooO_O0.OOOoo_.(control, controlTypeEnum);
						IL_158B:
						num2 = 342;
						if (!(control is CustomPictureBox))
						{
							IL_159A:
							num2 = 343;
							this.Pane.ToolTip1.SetToolTip(control, control2.ToolTipText);
						}
						IL_15B9:
						num2 = 344;
						if (O00O0_oo_.O_._0o_Oo0.().Relations.Count > 0)
						{
							IL_15D4:
							num2 = 345;
							if (Operators.CompareString(Form.f, OO_00oOO.ProjectFile, true) != 0)
							{
								IL_15EF:
								num2 = 346;
								Form.f = OO_00oOO.ProjectFile;
								IL_15FF:
								num2 = 347;
								Form.e = Form.c + "ProjectIdentify" + Form.d;
								IL_161E:
								num2 = 348;
								Form.a = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
								{
									Form.e,
									Form.e
								});
								IL_165D:
								num2 = 349;
								if (Form.a != null && !Form.a.IsNull("Config"))
								{
									IL_1681:
									num2 = 350;
									string text4 = o__Oo__OOO0_.oo00__O0_._oO.(Form.a["Config"].ToString(), O_0_O_00_.oO0o._oo0oO.(O00O0_oo_.O.oO__o.()), o__Oo__OOO0_.MD5Encrypt(O00O0_oo_.O.oO__o.()));
									IL_16B6:
									num2 = 351;
									Form.b = text4.Substring(0, text4.IndexOf("|"));
									IL_16D5:
									num2 = 352;
									Form.a = text4.Substring(text4.IndexOf("|") + 1);
									IL_16F5:
									num2 = 353;
									if (Operators.CompareString(OooOOo.Oo00o_.0.(Form.a.Substring(0, Form.a * 4), OooOOo.O0Ooo_.0O_oo0.(Form.b)), Form.a.Substring(Form.a * 4, 4), true) != 0)
									{
										IL_1736:
										num2 = 354;
										O00O0_oo_.O_._0o_Oo0.().Relations.Clear();
									}
								}
								else
								{
									IL_174D:
									num2 = 356;
									O00O0_oo_.O_._0o_Oo0.().Relations.Clear();
								}
							}
						}
						IL_1762:
						num2 = 357;
						if (controlTypeEnum <= ControlTypeEnum.NavBar)
						{
							if (controlTypeEnum == ControlTypeEnum.Button)
							{
								IL_19F6:
								num2 = 391;
								((Button)control).UseVisualStyleBackColor = true;
								goto IL_1CE7;
							}
							switch (controlTypeEnum)
							{
							case ControlTypeEnum.GroupBox:
							case ControlTypeEnum.Panel:
								break;
							case ControlTypeEnum.SplitContainer:
							{
								IL_1816:
								num2 = 363;
								SplitContainer splitContainer = (SplitContainer)control;
								IL_1825:
								num2 = 364;
								splitContainer.SplitterDistance = ((SplitContainer)control2).SplitterDistance2;
								IL_183E:
								num2 = 365;
								splitContainer.FixedPanel = ((SplitContainer)control2).FixedPanel2;
								IL_1857:
								num2 = 366;
								this.ooO0O_O.0o.(splitContainer.Panel1.Controls, dataRow, 1);
								IL_1872:
								num2 = 367;
								this.ooO0O_O.0o.(splitContainer.Panel2.Controls, dataRow, 2);
								IL_188D:
								splitContainer = null;
								goto IL_1CE7;
							}
							case ControlTypeEnum.PictureBox:
								IL_17F1:
								num2 = 361;
								this.ooO0O_O.0o.(((CustomPictureBox)control).PictureBox1.Controls, dataRow, -1);
								goto IL_1CE7;
							case ControlTypeEnum.TabControl:
							{
								IL_1895:
								num2 = 370;
								C1DockingTab c1DockingTab = (C1DockingTab)control;
								IL_18A4:
								num2 = 371;
								int num3 = c1DockingTab.TabPages.Count - 1;
								for (int j = 0; j <= num3; j++)
								{
									IL_18BF:
									num2 = 372;
									this.ooO0O_O.0o.(c1DockingTab.TabPages[j].Controls, dataRow, j);
									IL_18E2:
									num2 = 373;
								}
								IL_18F4:
								c1DockingTab = null;
								goto IL_1CE7;
							}
							default:
							{
								if (controlTypeEnum != ControlTypeEnum.NavBar)
								{
									goto IL_1CE7;
								}
								IL_18FC:
								num2 = 376;
								C1NavBar c1NavBar = (C1NavBar)control;
								IL_190B:
								num2 = 377;
								int num4 = c1NavBar.Panels.Count - 1;
								for (int k = 0; k <= num4; k++)
								{
									IL_1926:
									num2 = 378;
									this.ooO0O_O.0o.(c1NavBar.Panels[k].Controls, dataRow, k);
									IL_1949:
									num2 = 379;
								}
								IL_195B:
								c1NavBar = null;
								goto IL_1CE7;
							}
							}
						}
						else if (controlTypeEnum <= ControlTypeEnum.Gauges)
						{
							if (controlTypeEnum == ControlTypeEnum.RecordGrid)
							{
								IL_1A0E:
								num2 = 393;
								O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)control;
								IL_1A1D:
								num2 = 394;
								o0_OooO_o__.oo0.O_oOo.();
								IL_1A2A:
								num2 = 395;
								o0_OooO_o__.BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
								IL_1A38:
								o0_OooO_o__ = null;
								goto IL_1CE7;
							}
							if (controlTypeEnum != ControlTypeEnum.Gauges)
							{
								goto IL_1CE7;
							}
							IL_1A40:
							num2 = 398;
							C1Gauge c1Gauge = (C1Gauge)control;
							IL_1A4F:
							num2 = 399;
							c1Gauge.ItemClick += this.ooo_0_0o_.0O0.;
							IL_1A68:
							num2 = 400;
							c1Gauge.ItemDoubleClick += this.OO_.OO_O_.;
							IL_1A81:
							num2 = 401;
							c1Gauge.ItemStateChanged += this.o0O.O0oo_o00OO.;
							IL_1A9A:
							num2 = 402;
							c1Gauge.ItemMouseDown += this.O0_o0O_.0.;
							IL_1AB3:
							num2 = 403;
							c1Gauge.ItemMouseUp += this.o0O.O0oo_o00OO.;
							IL_1ACC:
							num2 = 404;
							c1Gauge.ItemMouseEnter += this.O0_o0O_.0.;
							IL_1AE5:
							num2 = 405;
							c1Gauge.ItemMouseLeave += this.oOoO_.0o_.;
							IL_1AFE:
							num2 = 406;
							c1Gauge.ItemMouseMove += this.oOoO_.0o_.;
							IL_1B17:
							c1Gauge = null;
							IL_1B1A:
							num2 = 408;
							IEnumerator enumerator2 = ((C1Gauge)control).Gauges.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								C1GaugeBase c1GaugeBase = (C1GaugeBase)obj2;
								IL_1B46:
								num2 = 409;
								c1GaugeBase.PointerDragMove += this.OO_.o.;
								IL_1B5F:
								num2 = 410;
								c1GaugeBase.PointerDragBegin += this.o_00o0O0._O__O.;
								IL_1B78:
								num2 = 411;
								c1GaugeBase.PointerDragEnd += this.O00_.OO__0.;
								IL_1B91:
								num2 = 412;
								c1GaugeBase.PointerDragCancel += this.Oo.__00.;
								IL_1BAA:
								num2 = 413;
								c1GaugeBase.ItemClick += this.ooo_0_0o_.0O0.;
								IL_1BC3:
								num2 = 414;
								c1GaugeBase.ItemDoubleClick += this.OO_.OO_O_.;
								IL_1BDC:
								num2 = 415;
								c1GaugeBase.ItemStateChanged += this.o0O.O0oo_o00OO.;
								IL_1BF5:
								num2 = 416;
								c1GaugeBase.ItemMouseDown += this.O0_o0O_.0.;
								IL_1C0E:
								num2 = 417;
								c1GaugeBase.ItemMouseUp += this.o0O.O0oo_o00OO.;
								IL_1C27:
								num2 = 418;
								c1GaugeBase.ItemMouseEnter += this.O0_o0O_.0.;
								IL_1C40:
								num2 = 419;
								c1GaugeBase.ItemMouseLeave += this.oOoO_.0o_.;
								IL_1C59:
								num2 = 420;
								c1GaugeBase.ItemMouseMove += this.oOoO_.0o_.;
								IL_1C72:
								num2 = 421;
								c1GaugeBase.FormatLabel += this.o0o.00OO.;
								IL_1C8B:
								num2 = 422;
								c1GaugeBase.PointerValueChanged += this.oOoO_.0o_.;
								IL_1CA4:
								num2 = 423;
							}
							IL_1CB6:
							num2 = 424;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
							IL_1CD1:
							num2 = 425;
							this.ooO0O_O.0o.(control.Controls, dataRow, -1);
							goto IL_1CE7;
						}
						else if (controlTypeEnum != ControlTypeEnum.Map)
						{
							if (controlTypeEnum != ControlTypeEnum.Table)
							{
								goto IL_1CE7;
							}
							IL_1963:
							num2 = 382;
							Table table6 = (Table)control2;
							IL_1972:
							num2 = 383;
							if (Operators.CompareString(table6.ColumnList, "", true) > 0)
							{
								IL_198D:
								num2 = 384;
								table.SetColVisibleWidth(table6.ColumnList);
							}
							IL_19A1:
							num2 = 385;
							table.FocusRect = table6.FocusRect;
							IL_19B5:
							num2 = 386;
							if (table.TableType == TableTypeEnum.SQLQuery)
							{
								IL_19C5:
								num2 = 387;
								table.DataTable.AllowEdit = false;
								goto IL_1CE7;
							}
							IL_19DD:
							num2 = 389;
							table.AllowEdit = table6.AllowEdit;
							goto IL_1CE7;
						}
						IL_17D6:
						num2 = 359;
						this.ooO0O_O.0o.(control.Controls, dataRow, -1);
					}
					IL_1CE7:
					num2 = 427;
				}
				IL_1CFD:
				goto IL_23FF;
				IL_1D02:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_23C0:
				goto IL_23F4;
				IL_23C2:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_23D2:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_23C2;
			}
			IL_23F4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_23FF:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BE5 RID: 15333 RVA: 0x0019DB90 File Offset: 0x0019BD90
		private DataTable <<EMPTY_NAME>>()
		{
			DataTable dataTable = new DataTable();
			string text = "一二三四五六七八九十";
			int num = 0;
			do
			{
				dataTable.Columns.Add("第" + Conversions.ToString(text[num]) + "列", typeof(string));
				num++;
			}
			while (num <= 9);
			int num2 = 0;
			do
			{
				dataTable.Rows.Add(dataTable.NewRow());
				num2++;
			}
			while (num2 <= 9);
			dataTable.AcceptChanges();
			return dataTable;
		}

		// Token: 0x06003BE6 RID: 15334 RVA: 0x0019DC08 File Offset: 0x0019BE08
		[o_00__("0710")]
		public void Close()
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
				if (this.Pane == null || this.Pane.IsDisposed || this.Pane.Parent == null)
				{
					goto IL_34D;
				}
				IL_34:
				num2 = 5;
				if (this.Pane.FindForm() != null && this.FormStyle != FormStyleEnum.DropDownForm)
				{
					goto IL_80;
				}
				IL_4C:
				num2 = 6;
				if (this.Pane.Parent == null)
				{
					goto IL_34D;
				}
				IL_5E:
				num2 = 7;
				this.Pane.Parent.Controls.Remove(this.Pane);
				goto IL_34D;
				IL_80:
				num2 = 9;
				this.Pane.oO0_o_._. = 1;
				IL_8F:
				num2 = 10;
				if (!this.IsMain && this.FormStyle != FormStyleEnum.并列)
				{
					goto IL_11B;
				}
				IL_A2:
				num2 = 11;
				FormEventArgs formEventArgs = new FormEventArgs(this);
				IL_AC:
				num2 = 12;
				string a_ = "BeforeClose_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				IL_D0:
				num2 = 13;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					formEventArgs
				}, false, this.mmname, false);
				IL_F3:
				num2 = 14;
				if (formEventArgs.Cancel && this.o_oOOo0.O.)
				{
					goto IL_34D;
				}
				IL_109:
				num2 = 17;
				this.ooO.0__.();
				IL_112:
				num2 = 18;
				this.OO0O.O0__o.();
				IL_11B:
				num2 = 19;
				if (!this.IsMain)
				{
					goto IL_18E;
				}
				IL_126:
				num2 = 20;
				if (this.Pane.FindForm() == Main.O0.oOO00.)
				{
					goto IL_153;
				}
				IL_13B:
				num2 = 21;
				this.Pane.FindForm().Close();
				goto IL_326;
				IL_153:
				num2 = 23;
				this.Pane.Parent.Text = "主窗口";
				IL_16B:
				num2 = 24;
				this.Pane.Parent.Controls.Remove(this.Pane);
				goto IL_326;
				IL_18E:
				num2 = 26;
				if (this.FormStyle != FormStyleEnum.停靠 && this.FormStyle != FormStyleEnum.共有)
				{
					goto IL_1DA;
				}
				IL_1A3:
				num2 = 27;
				if (this.O0_o_O.oOo. == null || this.O0_o_O.oOo..FindForm() == null)
				{
					goto IL_1DA;
				}
				IL_1BB:
				num2 = 28;
				if (!this.O0_o_O.oOo..AutoHiding)
				{
					goto IL_1DA;
				}
				IL_1CB:
				num2 = 29;
				this.O0_o_O.oOo..AutoHiding = false;
				IL_1DA:
				num2 = 30;
				switch (this.FormStyle)
				{
				case FormStyleEnum.并列:
				{
					IL_293:
					num2 = 43;
					Control parent = this.Pane.Parent;
					IL_2A3:
					num2 = 44;
					parent.Controls.Remove(this.Pane);
					IL_2B8:
					num2 = 45;
					parent.Parent.Controls.Remove(parent);
					IL_2CE:
					num2 = 46;
					parent.Dispose();
					break;
				}
				case FormStyleEnum.停靠:
				{
					IL_243:
					num2 = 34;
					Control parent2 = this.Pane.Parent;
					for (;;)
					{
						IL_287:
						num2 = 36;
						if (parent2 == null)
						{
							goto Block_10;
						}
						IL_255:
						num2 = 37;
						if (parent2 is O0_0_oO0)
						{
							break;
						}
						IL_27B:
						num2 = 40;
						parent2 = parent2.Parent;
					}
					IL_261:
					num2 = 38;
					((O0_0_oO0)parent2).O_Oo____.o__.(this.Pane);
					Block_10:
					break;
				}
				case FormStyleEnum.独立:
				case FormStyleEnum.模式:
				case FormStyleEnum.PopupForm:
				{
					IL_2DA:
					num2 = 48;
					Form form = this.Pane.FindForm();
					IL_2EA:
					num2 = 49;
					if (form.Visible)
					{
						goto IL_302;
					}
					IL_2F6:
					num2 = 50;
					this.o0o.00OO.(form, null);
					IL_302:
					num2 = 51;
					form.Close();
					IL_30C:
					num2 = 52;
					if (this.OO_0ooO0.0O_O_.)
					{
						break;
					}
					IL_317:
					num2 = 53;
					form.Controls.Clear();
					break;
				}
				case FormStyleEnum.共有:
					IL_211:
					num2 = 32;
					((C1DockingTab)this.Pane.Parent.Parent).Close((C1DockingTabPage)this.Pane.Parent);
					break;
				}
				IL_326:
				num2 = 55;
				if (this.Pane == null || this.Pane.IsDisposed)
				{
					goto IL_34D;
				}
				IL_33E:
				num2 = 57;
				this.Pane.oO0_o_._. = 0;
				IL_34D:
				goto IL_487;
				IL_352:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_448:
				goto IL_47C;
				IL_44A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_45A:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_44A;
			}
			IL_47C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_487:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BE7 RID: 15335 RVA: 0x0019E0C0 File Offset: 0x0019C2C0
		private o_o___O___oO <<EMPTY_NAME>>()
		{
			return new o_o___O___oO
			{
				ShowSingleTab = false,
				ShowCaption = true,
				Alignment = TabAlignment.Bottom,
				CanCloseTabs = true,
				CanAutoHide = true
			};
		}

		// Token: 0x06003BE8 RID: 15336 RVA: 0x0019E0EC File Offset: 0x0019C2EC
		[o_00__("2139")]
		public void OpenTo(string OtherTableName, int Width = 2147483647)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (this.O_.oo0.)
				{
					goto IL_A3;
				}
				IL_0D:
				num = 3;
				this.O_.oo0. = true;
				IL_16:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_1D:
				num = 5;
				if (!this.Opened || Operators.CompareString(this.ooO_Oo_O.0., OtherTableName, true) == 0)
				{
					goto IL_3E;
				}
				IL_36:
				num = 6;
				this.Close();
				IL_3E:
				num = 7;
				if (!OO_00oOO.Tables.get_Contains(OtherTableName) || OO_00oOO.Tables[OtherTableName].TableType != TableTypeEnum.Normal || OO_00oOO.Tables[OtherTableName].IsCopy)
				{
					goto IL_8F;
				}
				IL_71:
				num = 8;
				ooOOoOoOo_O a_ = Main.O0.oOO00..o0_O._oO00_0O.(OtherTableName);
				IL_7F:
				num = 9;
				this.O.o0O_O.(a_, Width, int.MaxValue);
				IL_8F:
				num = 10;
				this.O_.oo0. = false;
				IL_99:
				num = 11;
				this.ooO_Oo_O.0. = OtherTableName;
				IL_A3:
				goto IL_122;
				IL_A5:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_E3:
				goto IL_117;
				IL_E5:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_F5:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_E5;
			}
			IL_117:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_122:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BE9 RID: 15337 RVA: 0x0019E234 File Offset: 0x0019C434
		public System.Threading.Tasks.Task OpenAsync(params object[] args)
		{
			Form.h h = default(Form.h);
			h.a = this;
			h.a = args;
			h.a = -1;
			h.a = AsyncTaskMethodBuilder.Create();
			h.a.Start<Form.h>(ref h);
			return h.a.Task;
		}

		// Token: 0x06003BEA RID: 15338 RVA: 0x0019E288 File Offset: 0x0019C488
		public void CloseAsync()
		{
			Form.d d = default(Form.d);
			d.a = this;
			d.a = -1;
			d.a = AsyncVoidMethodBuilder.Create();
			d.a.Start<Form.d>(ref d);
		}

		// Token: 0x06003BEB RID: 15339 RVA: 0x0019E2C8 File Offset: 0x0019C4C8
		public void MoveAsync(int x, int y)
		{
			Form.i i = default(Form.i);
			i.a = this;
			i.b = x;
			i.c = y;
			i.a = -1;
			i.a = AsyncVoidMethodBuilder.Create();
			i.a.Start<Form.i>(ref i);
		}

		// Token: 0x06003BEC RID: 15340 RVA: 0x0019E318 File Offset: 0x0019C518
		public void Open(params object[] args)
		{
			if (args.Length == 0)
			{
				this.Open(int.MaxValue, int.MaxValue);
				return;
			}
			if (args.Length == 1)
			{
				this.Open(Conversions.ToInteger(args[0]), int.MaxValue);
				return;
			}
			if (args.Length == 2)
			{
				this.Open(Conversions.ToInteger(args[0]), Conversions.ToInteger(args[1]));
			}
		}

		// Token: 0x06003BED RID: 15341 RVA: 0x0019E374 File Offset: 0x0019C574
		[o_00__("0708")]
		public void Open(int x = 2147483647, int y = 2147483647)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (this.O_.oo0.)
				{
					goto IL_9F;
				}
				IL_0D:
				num = 3;
				this.O_.oo0. = true;
				IL_16:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_1D:
				num = 5;
				if (!this.Opened || Operators.CompareString(this.ooO_Oo_O.0., this.TableName, true) == 0)
				{
					goto IL_43;
				}
				IL_3B:
				num = 6;
				this.Close();
				IL_43:
				num = 7;
				ooOOoOoOo_O ooOOoOoOo_O = Main.O0.oOO00..o0_O._oO00_0O.(this.TableName);
				IL_56:
				num = 8;
				if (ooOOoOoOo_O != null || OO_00oOO.MainTable == null)
				{
					goto IL_7A;
				}
				IL_62:
				num = 9;
				ooOOoOoOo_O = Main.O0.oOO00..o0_O._oO00_0O.(OO_00oOO.MainTable.Name);
				IL_7A:
				num = 10;
				this.O.o0O_O.(ooOOoOoOo_O, x, y);
				IL_86:
				num = 11;
				this.O_.oo0. = false;
				IL_90:
				num = 12;
				this.ooO_Oo_O.0. = this.TableName;
				IL_9F:
				goto IL_125;
				IL_A4:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_E6:
				goto IL_11A;
				IL_E8:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_F8:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_E8;
			}
			IL_11A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_125:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BEE RID: 15342 RVA: 0x0019E4C0 File Offset: 0x0019C6C0
		private void <<EMPTY_NAME>>(ooOOoOoOo_O A_0, int A_1 = 2147483647, int A_2 = 2147483647)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				FormStyleEnum formStyle = this.FormStyle;
				if (formStyle > FormStyleEnum.停靠 && formStyle != FormStyleEnum.主窗口)
				{
					goto IL_54;
				}
				IL_11:
				num = 3;
				if (A_0 != null || Operators.CompareString(this.TableName, "", true) <= 0)
				{
					goto IL_54;
				}
				IL_2A:
				num = 4;
				MessageBox.Show("窗口[" + this.Name + "]指定的所有者表不存在，无法打开此窗口!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_E9B;
				IL_54:
				num = 7;
				this.O0_o_O.oOo. = null;
				IL_5D:
				num = 8;
				this.o_oOOo0.O. = true;
				IL_66:
				num = 9;
				if (this.Pane != null && !this.Pane.IsDisposed)
				{
					goto IL_87;
				}
				IL_7E:
				num = 10;
				this.Oo_0.o.();
				IL_87:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_8E:
				num = 12;
				if (this.Pane.FindForm() != null)
				{
					goto IL_E9B;
				}
				IL_A1:
				num = 14;
				if (this.FormStyle != FormStyleEnum.DropDownForm)
				{
					goto IL_C6;
				}
				IL_AD:
				num = 15;
				this.o0OOoo._.(this.Pane, new EventArgs());
				goto IL_E9B;
				IL_C6:
				num = 17;
				if (!this.o.oOoOOoO_.)
				{
					goto IL_DB;
				}
				IL_D1:
				num = 18;
				this.FormStyle = FormStyleEnum.模式;
				IL_DB:
				num = 19;
				if (this.FormStyle == FormStyleEnum.模式)
				{
					goto IL_FA;
				}
				IL_E7:
				num = 20;
				ShareLibriay.LockWindowUpdate(OO_00oOO.BaseMainForm.Handle);
				IL_FA:
				num = 21;
				this.oOOo0OOO_o_.O0.["Table"].ToString();
				IL_113:
				num = 22;
				if (A_0 == null && (this.FormStyle == FormStyleEnum.并列 || this.FormStyle == FormStyleEnum.停靠))
				{
					goto IL_E9B;
				}
				IL_130:
				num = 24;
				if (!this.IsMain)
				{
					goto IL_30F;
				}
				IL_13E:
				num = 25;
				IEnumerator<Form> enumerator = OO_00oOO.Forms.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Form form = enumerator.Current;
					IL_158:
					num = 26;
					if (form.IsMain && Operators.CompareString(form.TableName, this.TableName, true) == 0)
					{
						IL_179:
						num = 27;
						form.Close();
					}
					IL_183:
					num = 28;
				}
				IL_18F:
				num = 29;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_19D:
				num = 30;
				C1DockingTabPage c1DockingTabPage = A_0.O.o0ooo_0_oo_.().TabPages[0];
				IL_1B3:
				num = 31;
				c1DockingTabPage.SuspendLayout();
				IL_1BD:
				num = 32;
				this.Pane.Visible = false;
				IL_1CC:
				num = 33;
				this.Pane.SendToBack();
				IL_1DA:
				num = 34;
				c1DockingTabPage.Controls.Add(this.Pane);
				IL_1EF:
				num = 35;
				this.Pane.Dock = DockStyle.Fill;
				IL_1FE:
				num = 36;
				c1DockingTabPage.Text = this.Text;
				IL_20E:
				num = 37;
				if (!OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + this.ImageFile))
				{
					goto IL_244;
				}
				IL_22D:
				num = 38;
				c1DockingTabPage.Image = OO_00oOO.GetImage(this.ImageFile);
				goto IL_24F;
				IL_244:
				num = 40;
				c1DockingTabPage.Image = null;
				IL_24F:
				num = 41;
				if (!this.O0Ooo.ooo.())
				{
					goto IL_2EB;
				}
				IL_25D:
				num = 42;
				this.Pane.BringToFront();
				IL_26B:
				num = 43;
				this.Pane.Visible = true;
				IL_27A:
				num = 44;
				for (int i = c1DockingTabPage.Controls.Count - 1; i >= 0; i += -1)
				{
					IL_28F:
					num = 45;
					if (c1DockingTabPage.Controls[i] != this.Pane)
					{
						IL_2A8:
						num = 47;
						if (!(c1DockingTabPage.Controls[i] is O0_0_oO0))
						{
							IL_2C0:
							num = 49;
							c1DockingTabPage.Controls.Remove(c1DockingTabPage.Controls[i]);
						}
					}
					IL_2DD:
					num = 50;
				}
				IL_2EB:
				num = 51;
				c1DockingTabPage.ResumeLayout();
				IL_2F5:
				c1DockingTabPage = null;
				IL_2F8:
				num = 53;
				this.OOoo.o_.();
				IL_301:
				num = 54;
				this.o.o0oOo___0.();
				goto IL_E5F;
				IL_30F:
				num = 56;
				switch (this.FormStyle)
				{
				case FormStyleEnum.并列:
				{
					IL_346:
					num = 58;
					if (A_0.O.o0ooo_0_oo_.().TabPages.Count != 1)
					{
						goto IL_3A5;
					}
					IL_35C:
					num = 59;
					A_0.O.o0ooo_0_oo_.().TextDirection = TabTextDirectionEnum.Horizontal;
					IL_36B:
					num = 60;
					A_0.O.o0ooo_0_oo_.().Alignment = this.TabAlignment;
					IL_37F:
					num = 61;
					Main.O0.oOO00..O_00_ooO_o_.O.(Main.O0.oOO00..O_o.00O_00_O_0.(), new object[]
					{
						A_0.O.o0ooo_0_oo_.()
					});
					IL_3A5:
					num = 62;
					O00oOoooO0oO o00oOoooO0oO = new O00oOoooO0oO();
					IL_3AF:
					num = 63;
					o00oOoooO0oO.Text = this.Text;
					IL_3BF:
					num = 64;
					o00oOoooO0oO.Controls.Add(this.Pane);
					IL_3D4:
					num = 65;
					A_0.O.o0ooo_0_oo_.().TabPages.Add(o00oOoooO0oO);
					IL_3EA:
					num = 66;
					if (!OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + this.ImageFile))
					{
						goto IL_41E;
					}
					IL_409:
					num = 67;
					o00oOoooO0oO.Image = OO_00oOO.GetImage(this.ImageFile);
					IL_41E:
					num = 68;
					this.Pane.Dock = DockStyle.Fill;
					IL_42D:
					num = 69;
					this.oOoOoo.oOO00.();
					IL_436:
					num = 70;
					if (!this.O0Ooo.ooo.())
					{
						goto IL_E9B;
					}
					IL_444:
					num = 73;
					if (this.Pane == null)
					{
						break;
					}
					IL_452:
					num = 74;
					this.OOoo.o_.();
					IL_45B:
					num = 75;
					this.o.o0oOo___0.();
					break;
				}
				case FormStyleEnum.停靠:
				{
					IL_92B:
					num = 147;
					O0_0_oO0 o0_0_oO;
					switch (this.DockArea)
					{
					case DockAreaEnum.右:
						IL_962:
						num = 151;
						o0_0_oO = A_0.O0.0OO0_00o__.();
						goto IL_990;
					case DockAreaEnum.左:
						IL_952:
						num = 149;
						o0_0_oO = A_0.O.oo.();
						goto IL_990;
					case DockAreaEnum.上:
						IL_972:
						num = 153;
						o0_0_oO = A_0.O.o0ooo_0_oo_.();
						goto IL_990;
					}
					IL_982:
					num = 155;
					o0_0_oO = A_0.OOoo_O0__.00O.();
					IL_990:
					num = 157;
					if (A_1 == 2147483647 || A_2 != 2147483647)
					{
						goto IL_9B6;
					}
					IL_9A6:
					num = 158;
					o0_0_oO.oo_O0O.0_o_0__.(A_1);
					goto IL_A0F;
					IL_9B6:
					num = 160;
					switch (this.DockArea)
					{
					case DockAreaEnum.右:
					case DockAreaEnum.左:
						IL_9DD:
						num = 162;
						o0_0_oO.oo_O0O.0_o_0__.(this.Pane.Width);
						break;
					case DockAreaEnum.底:
					case DockAreaEnum.上:
						IL_9F7:
						num = 164;
						o0_0_oO.oo_O0O.0_o_0__.(this.Pane.Height);
						break;
					}
					IL_A0F:
					num = 166;
					C1DockingTabPage c1DockingTabPage2 = o0_0_oO.O_.__.(this.Pane, this.Text, this.DockTitle, OO_00oOO.GetImage(this.ImageFile), null, false);
					IL_A3D:
					num = 167;
					if (!this.O0Ooo.ooo.())
					{
						goto IL_E9B;
					}
					IL_A4E:
					num = 170;
					c1DockingTabPage2.TabVisible = true;
					IL_A5C:
					num = 171;
					c1DockingTabPage2.Parent.Visible = true;
					IL_A6F:
					num = 172;
					this.OOoo.o_.();
					IL_A7B:
					num = 173;
					this.o.o0oOo___0.();
					break;
				}
				case FormStyleEnum.独立:
				case FormStyleEnum.模式:
				case FormStyleEnum.PopupForm:
				{
					IL_A8C:
					num = 175;
					if (this.FormStyle != FormStyleEnum.PopupForm)
					{
						goto IL_AAA;
					}
					IL_A9B:
					num = 176;
					Form form2 = new o_O_O00O0O_o();
					goto IL_AB7;
					IL_AAA:
					num = 178;
					form2 = new OO0O00o__00();
					IL_AB7:
					num = 179;
					form2.FormClosed += this.o0o.00OO.;
					IL_AD0:
					num = 180;
					form2.FormClosing += this.o0o.00OO.;
					IL_AE9:
					num = 181;
					form2.Activated += this.O_o.0oo0Oo0_o.;
					IL_B02:
					num = 182;
					form2.Deactivate += this.o0.O_0.;
					IL_B1B:
					num = 183;
					form2.MinimizeBox = false;
					IL_B29:
					num = 184;
					form2.MaximizeBox = false;
					IL_B37:
					num = 185;
					form2.Text = this.Text;
					IL_B4A:
					num = 186;
					form2.StartPosition = this.StartPosition;
					IL_B5D:
					num = 187;
					if (this.FormStyle != FormStyleEnum.模式)
					{
						goto IL_BB1;
					}
					IL_B6C:
					num = 188;
					if (Main.O0.oOO00..Disposing || Main.O0.oOO00..IsDisposed)
					{
						goto IL_BC4;
					}
					IL_B8A:
					num = 190;
					if (!Main.O0.oOO00..Visible)
					{
						goto IL_BC4;
					}
					IL_B9C:
					num = 191;
					form2.TopMost = this.TopMost;
					goto IL_BC4;
					IL_BB1:
					num = 193;
					form2.TopMost = this.TopMost;
					IL_BC4:
					num = 194;
					form2.ShowIcon = this.ShowIcon;
					IL_BD7:
					num = 195;
					form2.ControlBox = this.ControlBox;
					IL_BEA:
					num = 196;
					form2.MaximizeBox = this.MaximizeBox;
					IL_BFD:
					num = 197;
					form2.MinimizeBox = this.MinimizeBox;
					IL_C10:
					num = 198;
					form2.ClientSize = new Size(this.Pane.Width, this.Pane.Height);
					IL_C38:
					num = 199;
					if (this.AllowResize)
					{
						goto IL_C54;
					}
					IL_C46:
					num = 200;
					form2.FormBorderStyle = FormBorderStyle.FixedDialog;
					IL_C54:
					num = 201;
					if (Operators.CompareString(this.ImageFile, "", true) <= 0)
					{
						goto IL_CB2;
					}
					IL_C6E:
					num = 202;
					if (!OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + this.ImageFile))
					{
						goto IL_CB2;
					}
					IL_C90:
					num = 203;
					form2.Icon = new Icon(O00O0_oo_.Oo.O_. + this.ImageFile);
					IL_CB2:
					num = 204;
					if (A_1 == 2147483647 || A_2 == 2147483647)
					{
						goto IL_CF0;
					}
					IL_CC8:
					num = 205;
					form2.StartPosition = FormStartPosition.Manual;
					IL_CD6:
					num = 206;
					this.Left = A_1;
					IL_CE3:
					num = 207;
					this.Top = A_2;
					IL_CF0:
					num = 208;
					if (form2.StartPosition != FormStartPosition.Manual)
					{
						goto IL_D1D;
					}
					IL_CFF:
					num = 209;
					form2.Location = new Point(this.Left, this.Top);
					IL_D1D:
					num = 210;
					form2.Controls.Add(this.Pane);
					IL_D35:
					num = 211;
					this.Pane.Dock = DockStyle.Fill;
					IL_D47:
					num = 212;
					form2.ShowInTaskbar = false;
					IL_D55:
					num = 213;
					if (!this.O0Ooo.ooo.())
					{
						goto IL_E9B;
					}
					IL_D66:
					num = 215;
					if (!this.AutoLayout)
					{
						goto IL_DB0;
					}
					IL_D74:
					num = 216;
					this.sizer = new C1SizerLight();
					IL_D85:
					num = 217;
					this.sizer.SetAutoResize(form2, true);
					IL_D99:
					num = 218;
					this.sizer.ResizeFonts = this.AutoResizeFonts;
					IL_DB0:
					num = 219;
					if (this.FormStyle != FormStyleEnum.PopupForm)
					{
						goto IL_DDB;
					}
					IL_DBF:
					num = 220;
					form2.MaximizeBox = false;
					IL_DCD:
					num = 221;
					form2.MinimizeBox = false;
					IL_DDB:
					num = 222;
					if (this.FormStyle != FormStyleEnum.独立 && this.FormStyle != FormStyleEnum.PopupForm)
					{
						goto IL_E14;
					}
					IL_DF3:
					num = 223;
					form2.Owner = Main.O0.oOO00.;
					IL_E05:
					num = 224;
					form2.Show();
					break;
					IL_E14:
					num = 226;
					if (!this.o.oOoOOoO_.)
					{
						goto IL_E51;
					}
					IL_E22:
					num = 227;
					form2.ShowInTaskbar = true;
					IL_E30:
					num = 228;
					form2.ShowDialog();
					IL_E3E:
					num = 229;
					OO_00oOO.Forms.Oo_o._0Oo. = null;
					break;
					IL_E51:
					num = 231;
					form2.ShowDialog();
					break;
				}
				case FormStyleEnum.共有:
				{
					IL_469:
					num = 77;
					C1DockingTabPage c1DockingTabPage3 = new C1DockingTabPage();
					IL_473:
					num = 78;
					C1DockingTab c1DockingTab = null;
					IL_479:
					num = 79;
					c1DockingTabPage3.Text = this.Text;
					IL_489:
					num = 80;
					Main.O0.oOO00..SuspendLayout();
					IL_496:
					num = 81;
					switch (this.DockArea)
					{
					case DockAreaEnum.右:
						IL_7BD:
						num = 122;
						Main.O0.oOO00..OOOO_O00.__0.();
						IL_7CB:
						num = 123;
						c1DockingTab = Main.O0.oOO00..OOOO_O00.__0.();
						IL_7DA:
						num = 124;
						Main.O0.oOO00..OOOO_O00.__0.().Width = this.Pane.Width;
						IL_7F7:
						num = 125;
						Main.O0.oOO00..OOOO_O00.__0.();
						IL_805:
						num = 126;
						c1DockingTab = Main.O0.oOO00..OOOO_O00.__0.();
						break;
					case DockAreaEnum.底:
					{
						IL_5BA:
						num = 96;
						if (Main.O0.oOO00..O0O__.00_00_. != null)
						{
							goto IL_678;
						}
						IL_5CC:
						num = 97;
						Main.O0.oOO00..O0O__.00_00_. = new C1CommandDock();
						IL_5DE:
						num = 98;
						Main.O0.oOO00..O0O__.00_00_..Dock = DockStyle.Bottom;
						IL_5F1:
						num = 99;
						Main.O0.oOO00..O0O__.00_00_..AllowFloat = false;
						IL_604:
						num = 100;
						Main.O0.oOO00..Controls.Add(Main.O0.oOO00..O0O__.00_00_.);
						IL_620:
						num = 101;
						Main.O0.oOO00..O.OOOOO_o__0.(this.OO.OO0oooo0.());
						IL_633:
						num = 102;
						Main.O0.oOO00..O0O__.00_00_..Controls.Add(Main.O0.oOO00..O0Ooo.Oo.());
						IL_654:
						num = 103;
						Main.O0.oOO00..O0O__.00_00_..BringToFront();
						IL_666:
						num = 104;
						Main.O0.oOO00..oO00_.O.().BringToFront();
						IL_678:
						num = 105;
						Main.O0.oOO00..O0Ooo.Oo.().Height = this.Pane.Height + SystemInformation.HorizontalScrollBarHeight;
						IL_69B:
						num = 106;
						C1CommandDock o0O__.00_00_. = Main.O0.oOO00..O0O__.00_00_.;
						IL_6A9:
						num = 107;
						c1DockingTab = Main.O0.oOO00..O0Ooo.Oo.();
						break;
					}
					case DockAreaEnum.左:
					{
						IL_4BD:
						num = 83;
						if (Main.O0.oOO00..oO.0OOo_o0_0. != null)
						{
							goto IL_57B;
						}
						IL_4CF:
						num = 84;
						Main.O0.oOO00..oO.0OOo_o0_0. = new C1CommandDock();
						IL_4E1:
						num = 85;
						Main.O0.oOO00..oO.0OOo_o0_0..Dock = DockStyle.Left;
						IL_4F4:
						num = 86;
						Main.O0.oOO00..oO.0OOo_o0_0..AllowFloat = false;
						IL_507:
						num = 87;
						Main.O0.oOO00..Controls.Add(Main.O0.oOO00..oO.0OOo_o0_0.);
						IL_523:
						num = 88;
						Main.O0.oOO00..Oo0oo0ooO0._0.(this.OO.OO0oooo0.());
						IL_536:
						num = 89;
						Main.O0.oOO00..oO.0OOo_o0_0..Controls.Add(Main.O0.oOO00..oO_0.O00O_.());
						IL_557:
						num = 90;
						Main.O0.oOO00..oO.0OOo_o0_0..BringToFront();
						IL_569:
						num = 91;
						Main.O0.oOO00..oO00_.O.().BringToFront();
						IL_57B:
						num = 92;
						Main.O0.oOO00..oO_0.O00O_.().Width = this.Pane.Width;
						IL_598:
						num = 93;
						C1CommandDock oO.0OOo_o0_0. = Main.O0.oOO00..oO.0OOo_o0_0.;
						IL_5A6:
						num = 94;
						c1DockingTab = Main.O0.oOO00..oO_0.O00O_.();
						break;
					}
					case DockAreaEnum.上:
					{
						IL_6BD:
						num = 109;
						if (Main.O0.oOO00..Oo0_o0.__0o. != null)
						{
							goto IL_77B;
						}
						IL_6CF:
						num = 110;
						Main.O0.oOO00..Oo0_o0.__0o. = new C1CommandDock();
						IL_6E1:
						num = 111;
						Main.O0.oOO00..Oo0_o0.__0o..Dock = DockStyle.Top;
						IL_6F4:
						num = 112;
						Main.O0.oOO00..Oo0_o0.__0o..AllowFloat = false;
						IL_707:
						num = 113;
						Main.O0.oOO00..Controls.Add(Main.O0.oOO00..Oo0_o0.__0o.);
						IL_723:
						num = 114;
						Main.O0.oOO00..o0__0.oo0.(this.OO.OO0oooo0.());
						IL_736:
						num = 115;
						Main.O0.oOO00..Oo0_o0.__0o..Controls.Add(Main.O0.oOO00..o0_O._oO00_0O.());
						IL_757:
						num = 116;
						Main.O0.oOO00..Oo0_o0.__0o..BringToFront();
						IL_769:
						num = 117;
						Main.O0.oOO00..oO00_.O.().BringToFront();
						IL_77B:
						num = 118;
						Main.O0.oOO00..o0_O._oO00_0O.().Height = this.Pane.Height + SystemInformation.HorizontalScrollBarHeight;
						IL_79E:
						num = 119;
						C1CommandDock oo0_o0.__0o. = Main.O0.oOO00..Oo0_o0.__0o.;
						IL_7AC:
						num = 120;
						c1DockingTab = Main.O0.oOO00..o0_O._oO00_0O.();
						break;
					}
					}
					IL_814:
					num = 128;
					c1DockingTabPage3.Controls.Add(this.Pane);
					IL_82C:
					num = 129;
					if (this.Pane == null)
					{
						goto IL_E9B;
					}
					IL_83D:
					num = 131;
					c1DockingTabPage3.TabVisible = false;
					IL_84B:
					num = 132;
					c1DockingTab.TabPages.Add(c1DockingTabPage3);
					IL_860:
					num = 133;
					this.Pane.Dock = DockStyle.Fill;
					IL_872:
					num = 134;
					c1DockingTab.ShowCaption = this.ShowDockCaption;
					IL_885:
					num = 135;
					c1DockingTab.CanCloseTabs = this.ShowCloseButton;
					IL_898:
					num = 136;
					c1DockingTab.AutoHiding = this.AutoHide;
					IL_8AB:
					num = 137;
					if (!this.O0Ooo.ooo.())
					{
						goto IL_8E4;
					}
					IL_8B9:
					num = 138;
					c1DockingTabPage3.TabVisible = true;
					IL_8C7:
					num = 139;
					c1DockingTab.Visible = true;
					IL_8D5:
					num = 140;
					c1DockingTab.SelectedTab = c1DockingTabPage3;
					IL_8E4:
					num = 141;
					this.oOoOoo.oOO00.();
					IL_8F0:
					num = 142;
					Main.O0.oOO00..ResumeLayout();
					IL_900:
					num = 143;
					this.O0_o_O.oOo. = c1DockingTab;
					IL_90E:
					num = 144;
					this.OOoo.o_.();
					IL_91A:
					num = 145;
					this.o.o0oOo___0.();
					break;
				}
				}
				IL_E5F:
				num = 233;
				if (this.FormStyle == FormStyleEnum.模式)
				{
					goto IL_E7F;
				}
				IL_E6E:
				num = 234;
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
				IL_E7F:
				num = 235;
				Application.DoEvents();
				IL_E8A:
				num = 236;
				Main.O0.oOO00..o00.oOOo0oOo_. = true;
				IL_E9B:
				goto IL_12A1;
				IL_EA0:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1262:
				goto IL_1296;
				IL_1264:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_1274:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_1264;
			}
			IL_1296:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_12A1:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003BEF RID: 15343 RVA: 0x0019F794 File Offset: 0x0019D994
		private bool <<EMPTY_NAME>>()
		{
			FormEventArgs formEventArgs = new FormEventArgs(this);
			string a_ = "AfterLoad_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				formEventArgs
			}, true, this.mmname, false);
			return this.Pane != null;
		}

		// Token: 0x06003BF0 RID: 15344 RVA: 0x0019F7F0 File Offset: 0x0019D9F0
		private void <<EMPTY_NAME>>()
		{
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
			Application.DoEvents();
			FormEventArgs formEventArgs = new FormEventArgs(this);
			string a_ = "AfterShow_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				formEventArgs
			}, true, this.mmname, false);
		}

		// Token: 0x06003BF1 RID: 15345 RVA: 0x0019F854 File Offset: 0x0019DA54
		public void ShowAsync(params object[] args)
		{
			Form.a a = default(Form.a);
			a.a = this;
			a.a = args;
			a.a = -1;
			a.a = AsyncVoidMethodBuilder.Create();
			a.a.Start<Form.a>(ref a);
		}

		// Token: 0x06003BF2 RID: 15346 RVA: 0x0019F89C File Offset: 0x0019DA9C
		public void Show(params object[] args)
		{
			if (args.Length == 0)
			{
				this.Show(int.MaxValue, int.MaxValue);
				return;
			}
			if (args.Length == 1)
			{
				this.Show(Conversions.ToInteger(args[0]), int.MaxValue);
				return;
			}
			if (args.Length == 2)
			{
				this.Show(Conversions.ToInteger(args[0]), Conversions.ToInteger(args[1]));
			}
		}

		// Token: 0x06003BF3 RID: 15347 RVA: 0x0019F8F8 File Offset: 0x0019DAF8
		[o_00__("0709")]
		public void Show(int x = 2147483647, int y = 2147483647)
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
				this.Open(x, y);
				IL_11:
				num2 = 3;
				if (this.FormStyle == FormStyleEnum.模式)
				{
					goto IL_225;
				}
				IL_1F:
				num2 = 5;
				if (this.Pane == null || this.Pane.FindForm() == null || this.Pane.IsDisposed)
				{
					goto IL_225;
				}
				IL_4C:
				num2 = 7;
				if (!this.IsMain && this.FormStyle != FormStyleEnum.并列)
				{
					goto IL_8A;
				}
				IL_5E:
				num2 = 8;
				C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)this.Pane.Parent;
				IL_71:
				num2 = 9;
				((C1DockingTab)c1DockingTabPage.Parent).SelectedTab = c1DockingTabPage;
				goto IL_206;
				IL_8A:
				num2 = 11;
				switch (this.FormStyle)
				{
				case FormStyleEnum.停靠:
				{
					IL_10E:
					num2 = 16;
					Control parent = this.Pane.Parent;
					for (;;)
					{
						IL_1CE:
						num2 = 18;
						if (parent == null)
						{
							break;
						}
						IL_123:
						num2 = 19;
						if (parent is C1DockingTabPage)
						{
							IL_12F:
							num2 = 20;
							if (((C1DockingTabPage)parent).Parent is C1DockingTab)
							{
								IL_145:
								num2 = 21;
								((C1DockingTab)parent.Parent).SelectedTab = (C1DockingTabPage)parent;
							}
						}
						else
						{
							IL_162:
							num2 = 23;
							if (parent is C1NavBarPanel)
							{
								IL_16E:
								num2 = 24;
								((C1NavBar)parent.Parent).SelectedButton = ((C1NavBarPanel)parent).Button;
							}
							else
							{
								IL_190:
								num2 = 26;
								if (parent is C1DockingTab)
								{
									IL_19C:
									num2 = 27;
									C1DockingTab c1DockingTab = (C1DockingTab)parent;
									IL_1A8:
									num2 = 28;
									if (c1DockingTab.AutoHiding)
									{
										IL_1B4:
										num2 = 29;
										c1DockingTab.AutoHiding = false;
									}
									IL_1BF:
									c1DockingTab = null;
								}
							}
						}
						IL_1C2:
						num2 = 31;
						parent = parent.Parent;
					}
					break;
				}
				case FormStyleEnum.独立:
				case FormStyleEnum.PopupForm:
					IL_1DA:
					num2 = 34;
					if (this.Pane == null || this.Pane.IsDisposed)
					{
						break;
					}
					IL_1F2:
					num2 = 35;
					this.Pane.FindForm().Visible = true;
					break;
				case FormStyleEnum.共有:
					IL_BF:
					num2 = 13;
					if (!(this.Pane.Parent.Parent is C1DockingTab))
					{
						break;
					}
					IL_DC:
					num2 = 14;
					((C1DockingTab)this.Pane.Parent.Parent).SelectedTab = (C1DockingTabPage)this.Pane.Parent;
					break;
				}
				IL_206:
				num2 = 37;
				if (!this.Pane.CanFocus)
				{
					goto IL_225;
				}
				IL_216:
				num2 = 38;
				this.Pane.Focus();
				IL_225:
				goto IL_313;
				IL_22A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2D4:
				goto IL_308;
				IL_2D6:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2E6:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2D6;
			}
			IL_308:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_313:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06003BF4 RID: 15348 RVA: 0x0019FC3C File Offset: 0x0019DE3C
		// (set) Token: 0x06003BF5 RID: 15349 RVA: 0x0019FC86 File Offset: 0x0019DE86
		public bool Visible
		{
			get
			{
				return (this.FormStyle == FormStyleEnum.独立 || this.FormStyle == FormStyleEnum.PopupForm) && this.Pane != null && !this.Pane.IsDisposed && this.Pane.FindForm().Visible;
			}
			set
			{
				if ((this.FormStyle == FormStyleEnum.独立 || this.FormStyle == FormStyleEnum.PopupForm) && this.Pane != null && !this.Pane.IsDisposed)
				{
					this.Pane.FindForm().Visible = value;
				}
			}
		}

		// Token: 0x06003BF6 RID: 15350 RVA: 0x0019FCC0 File Offset: 0x0019DEC0
		[o_00__("1409")]
		public bool ExistControl(string Name)
		{
			Control control = null;
			if (this.Pane != null && !this.Pane.IsDisposed)
			{
				control = this.O.0oOO000_0.(this.Pane.Controls, Name);
			}
			return control != null;
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x0019FCFB File Offset: 0x0019DEFB
		[o_00__("0706")]
		public ControlCollection Controls
		{
			get
			{
				return this.oo_.Ooo0.;
			}
		}

		// Token: 0x06003BF8 RID: 15352 RVA: 0x0019FD04 File Offset: 0x0019DF04
		private Control <<EMPTY_NAME>>(ControlTypeEnum A_0, string A_1)
		{
			switch (A_0)
			{
			case ControlTypeEnum.Label:
				return new Foxtable.WinForm.Label(new oOoOO_0o_O0());
			case ControlTypeEnum.TextBox:
				return new TextBox(new Ooo_0ooo_());
			case ControlTypeEnum.Button:
				return new Button(new C1Button
				{
					FlatStyle = FlatStyle.Standard,
					VisualStyle = C1.Win.C1Input.VisualStyle.System,
					UseVisualStyleBackColor = true
				});
			case ControlTypeEnum.CheckBox:
				return new CheckBox(new CustomCheckBox());
			case ControlTypeEnum.RadioButton:
				return new RadioButton(new O0o0oOooOo_());
			case ControlTypeEnum.ComboBox:
				return new ComboBox(new oo00o0o_00O
				{
					ooo_o._0O_0o0. = this
				});
			case ControlTypeEnum.NumericComboBox:
				return new NumericComboBox(new ooOo_());
			case ControlTypeEnum.TopicBar:
				return new TopicBar(new Oooo0o___
				{
					Size = new Size(221, 250),
					Padding = new Padding(10)
				});
			case ControlTypeEnum.DateTimePicker:
				return new DateTimePicker(new o0O0o0Oo());
			case ControlTypeEnum.ListBox:
				return new ListBox(new CustomListBox());
			case ControlTypeEnum.CheckedListBox:
				return new CheckedListBox(new CustomCheckedListBox
				{
					CheckOnClick = true
				});
			case ControlTypeEnum.GroupBox:
				return new GroupBox(new GroupBox());
			case ControlTypeEnum.Panel:
				return new Panel(new Panel());
			case ControlTypeEnum.SplitContainer:
				return new SplitContainer(new SplitContainer());
			case ControlTypeEnum.PictureBox:
				return new PictureBox(new CustomPictureBox(this));
			case ControlTypeEnum.TabControl:
				return new TabControl(new o0OooOO00_OO_());
			case ControlTypeEnum.TreeView:
				return new TreeView(new Oo_ooO0O
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.ProgressBar:
				return new ProgressBar(new OO_O());
			case ControlTypeEnum.Chart:
			{
				C1Chart a_ = new C1Chart();
				new Chart(a_).oo0.00o.();
				return new Chart(a_);
			}
			case ControlTypeEnum.PictureViewer:
				return new PictureViewer(new PictureViewer
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.FileManager:
				return new FileManager(new FileManager
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.ColorLabel:
				return new ColorLabel(new CustomColorLabel());
			case ControlTypeEnum.CheckedComboBox:
				return new CheckedComboBox(new O_0Oo_00o());
			case ControlTypeEnum.NavBar:
			{
				oo_0oo00_ oo_0oo00_ = new oo_0oo00_();
				oo_0oo00_.Panels.Clear();
				return new NavBar(oo_0oo00_);
			}
			case ControlTypeEnum.WebBrowser:
				return new WebBrowser(new O00_o0());
			case ControlTypeEnum.Painter:
				return new Painter(new Oo0oO());
			case ControlTypeEnum.Line:
				return new Line(new LineControl());
			case ControlTypeEnum.BarCode:
				return new BarCode(new O_00_0
				{
					Size = new Size(221, 40)
				});
			case ControlTypeEnum.DropDownBox:
				return new DropDownBox(new OoOO_O__oo());
			case ControlTypeEnum.Calendar:
				return new Calendar(new MonthCalendar
				{
					FirstDayOfWeek = Day.Monday
				});
			case ControlTypeEnum.TrackBar:
				return new TrackBar(new O0_00_OO());
			case ControlTypeEnum.RecordGrid:
				return new RecordGrid(new O0_OooO_o__
				{
					Size = new Size(200, 250)
				});
			case ControlTypeEnum.TimeSpanBox:
				return new TimeSpanBox(new o0_0());
			case ControlTypeEnum.ListView:
				return new ListView(new O0o__o_0O_());
			case ControlTypeEnum.FilterTree:
				return new FilterTree(new o_0O0O_o_
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.LoadTree:
				return new LoadTree(new O_oooO_ooOO
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.InlineTree:
				return new InlineTree(new o__OO__O0_ooO
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.LayersTree:
				return new LayersTree(new O00_0o0
				{
					Size = new Size(221, 250)
				});
			case ControlTypeEnum.FontPicker:
				return new FontPicker(new o00());
			case ControlTypeEnum.ColorPicker:
				return new ColorPicker(new o_O00O____o0_());
			case ControlTypeEnum.Gauges:
			{
				oO0O a_2 = new oO0O();
				new Gauges(a_2);
				return new Gauges(a_2);
			}
			case ControlTypeEnum.GanttView:
			{
				GanttView ganttView = new GanttView(false);
				new GanttView(ganttView);
				ganttView.LoadXml(OO_00oOO.FileSys.GetParentPath(Application.ExecutablePath) + "\\ganttview.default.xml");
				return new GanttView(ganttView);
			}
			case ControlTypeEnum.PDFViewer:
				return new PDFViewer(new C1FlexViewer());
			case ControlTypeEnum.Map:
			{
				GeoMap a_3 = new GeoMap();
				new Map(a_3);
				return new Map(a_3);
			}
			case ControlTypeEnum.WebViewer:
				return new WebViewer(new WebViewer());
			}
			return null;
		}

		// Token: 0x06003BF9 RID: 15353 RVA: 0x001A0208 File Offset: 0x0019E408
		[o_00__("1409")]
		public object CreateControl(string Name, ControlTypeEnum Type)
		{
			Control control = this.OO.OO0oooo0.(Type, Name);
			control.BaseControl.Tag = "AddbyUserCode";
			control.Name = Name;
			control.O0_.__0o. = this;
			this.o__0.o.(control.BaseControl);
			Main.O0.oOO00..o_._OO.(new object[]
			{
				control.BaseControl
			});
			return control;
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x001A0264 File Offset: 0x0019E464
		[o_00__("1919")]
		public Table CreateTable(string Name, string TableName, bool IsCopy)
		{
			Table result;
			if (!OO_00oOO.Tables.get_Contains(TableName))
			{
				result = null;
			}
			else
			{
				Table table2;
				if (IsCopy)
				{
					if (TableName.IndexOf(".") > 0)
					{
						TableName = TableName.Substring(TableName.LastIndexOf(".") + 1);
					}
					OOOoO__0_o0 a_ = new OOOoO__0_o0(O00O0_oo_.o0._OO.().Tables[TableName], this.Name + "_" + Name);
					Table table = new Table(a_);
					table.foxGrid.Name = Name;
					table2 = new Table(table.foxGrid);
					OO_00oOO.Tables.ooo__Oo.OOO.(table);
				}
				else
				{
					table2 = new Table(OO_00oOO.Tables[TableName].foxGrid);
					Control baseControl = table2.BaseControl;
					baseControl.Name = Name;
					if (OO_00oOO.Tables[TableName].IsRelation)
					{
						for (Control parent = baseControl.Parent; parent != null; parent = parent.Parent)
						{
							if (!(parent is FormPanel) && parent is O0_0_oO0)
							{
								((O0_0_oO0)parent).O_Oo____.o__.(baseControl);
								break;
							}
						}
					}
				}
				table2.BaseControl.Dock = DockStyle.None;
				result = table2;
			}
			return result;
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x001A0380 File Offset: 0x0019E580
		internal Table <<EMPTY_NAME>>(string A_0, bool A_1, string A_2, string A_3)
		{
			OleDbConnection a_ = null;
			string text = this.Name + "_" + A_0;
			string a_2 = "";
			HttpClient httpClient = null;
			if (Operators.CompareString(A_3, "", true) > 0)
			{
				if (O00O0_oo_.O.o0o_.().ContainsKey(A_3))
				{
					a_ = O00O0_oo_.O.o0o_.()[A_3];
					A_2 = OooOOoOOo.OoO_0_OoO_._.(a_, A_2, false);
				}
				else
				{
					if (!O00O0_oo_.oo___O0OO.0.().ContainsKey(A_3))
					{
						throw new Exception("没有找到数据源\"" + A_3 + "!\"");
					}
					OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[A_3];
					A_2 = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., A_2, false);
					httpClient = oo00OOO.o_.O0O_O0o0.();
					httpClient.Select = A_2;
					if (!A_1)
					{
						httpClient.FormData["Action"] = 1.ToString();
					}
					else
					{
						httpClient.FormData["Action"] = 2.ToString();
					}
				}
			}
			else
			{
				a_ = O00O0_oo_.O_._0o_Oo0.();
			}
			if (!A_1)
			{
				a_2 = "?";
			}
			OooOOo.O0o_ooo.o.(a_, A_2, text, O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, a_2, true, O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.User, O00O0_oo_.O_._0o_Oo0.(), 30, null, "", httpClient);
			OO_00oOO.DataTables[text].Oo0O._.();
			Table table = new Table(O00O0_oo_.o.0_o0.()[text]);
			if (A_1)
			{
				table.TableType = TableTypeEnum.SQLQuery;
				table.DataTable.AllowEdit = false;
			}
			else
			{
				table.TableType = TableTypeEnum.SQLTable;
			}
			OO_00oOO.Tables.ooo__Oo.OOO.(table);
			table.foxGrid.Dock = DockStyle.None;
			table.foxGrid.Name = A_0;
			return new Table(table.foxGrid);
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x001A051F File Offset: 0x0019E71F
		[o_00__("1919")]
		public Table CreateSQLTable(string Name, string SqlText, string ConnectionName)
		{
			return this.OO.OO0oooo0.(Name, false, SqlText, ConnectionName);
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x001A052B File Offset: 0x0019E72B
		[o_00__("1919")]
		public Table CreateSQLQuery(string Name, string SqlText, string ConnectionName)
		{
			return this.OO.OO0oooo0.(Name, true, SqlText, ConnectionName);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x001A0538 File Offset: 0x0019E738
		[o_00__("1409")]
		public void AddControl(Control Control)
		{
			this.Pane.Controls.Add(Control.BaseControl);
			if (Control.BaseControl is oO0__0Oo0)
			{
				Table o.OoO00OOo0O0o. = ((oO0__0Oo0)Control.BaseControl).o.OoO00OOo0O0o.;
				if (o.OoO00OOo0O0o..TableType != TableTypeEnum.Normal || o.OoO00OOo0O0o..IsCopy)
				{
					o.OoO00OOo0O0o..o0000o0.00_.(true);
				}
			}
			Control.TopMost = true;
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x001A059C File Offset: 0x0019E79C
		internal void <<EMPTY_NAME>>(Control A_0)
		{
			if (A_0 is CustomPictureBox)
			{
				A_0 = ((CustomPictureBox)A_0).PictureBox1;
				A_0.Tag = RuntimeHelpers.GetObjectValue(A_0.Parent.Tag);
			}
			Control control = A_0;
			control.Enter += this.oOOoOo_o_O._O.;
			control.Leave += this.oO_OooO_.0_Oo_.;
			control.Validating += this.O0_0__0o._00o.;
			control.KeyPress += this.O0___OOO._.;
			control.KeyDown += this.O_.00O0OoOOo.;
			control.KeyUp += this.O0___OOO._.;
			control.Click += this.O0O_0O.oOO_oO.;
			control.MouseClick += this.O.oo0o.;
			control.DoubleClick += this.O_00_.o0.;
			control.MouseEnter += this.o_0o_.0.;
			control.MouseLeave += this.o0O__._o0O.;
			control.MouseHover += this.ooo_.O.;
			control.MouseMove += this.oo_O.0O0Oo.;
			control.MouseDown += this.OO0oo.Oo0o0.;
			control.MouseUp += this.o_OO._O_.;
			if (A_0 is C1TextBox)
			{
				C1TextBox c1TextBox = (C1TextBox)A_0;
				c1TextBox.ValueChanged += this.Ooo0_oOoOo.O.;
				c1TextBox.TextChanged += this.O00.0_o0.;
			}
			if (A_0 is CheckBox)
			{
				((CheckBox)A_0).CheckedChanged += this.Oo.Oo0oooo0_.;
			}
			if (A_0 is RadioButton)
			{
				((RadioButton)A_0).CheckedChanged += this.Oo.Oo0oooo0_.;
			}
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x001A075C File Offset: 0x0019E95C
		[o_00__("1409")]
		public void RemoveControl(string Name)
		{
			Control control = this.O.0oOO000_0.(this.Pane.Controls, Name);
			if (control != null)
			{
				Control baseControl = control.BaseControl;
				O_0_OoOoO.O__o0O__oO._.(baseControl.Parent.Controls, baseControl);
			}
			this.PrintSettings.Refresh();
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x001A07A4 File Offset: 0x0019E9A4
		public void ClearControl()
		{
			for (int i = this.Pane.Controls.Count - 1; i >= 0; i += -1)
			{
				Control a_ = this.Pane.Controls[i];
				O_0_OoOoO.O__o0O__oO._.(this.Pane.Controls, a_);
			}
			this.PrintSettings.Refresh();
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x001A07FC File Offset: 0x0019E9FC
		internal Control <<EMPTY_NAME>>(Control.ControlCollection A_0, string A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					Control control = (Control)obj;
					if (Operators.CompareString(control.Name, A_1, true) == 0)
					{
						Control control2 = oooO0.O_0.Oo_00.(control);
						if (control2 != null)
						{
							return control2;
						}
					}
					Control control3 = null;
					if (control.Controls.Count > 0 && !(control is PictureViewer) && !(control is FileManager))
					{
						control3 = this.O.0oOO000_0.(control.Controls, A_1);
					}
					if (control3 != null)
					{
						return control3;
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
			return null;
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x06003C03 RID: 15363 RVA: 0x001A08A4 File Offset: 0x0019EAA4
		public object ActiveControl
		{
			get
			{
				object result;
				if (this.Pane == null)
				{
					result = null;
				}
				else if (this.Pane.IsDisposed || this.Pane.Disposing)
				{
					result = null;
				}
				else
				{
					result = this.O.0oOO000_0.(this.Pane.Controls);
				}
				return result;
			}
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x001A08F0 File Offset: 0x0019EAF0
		private object <<EMPTY_NAME>>(Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					Control control = (Control)obj;
					if (control.Focused || control.ContainsFocus)
					{
						if (control.Controls.Count == 0 || control is FileManager || control is PictureViewer || control is oO0__0Oo0 || control is O0_OooO_o__)
						{
							object obj2 = oooO0.O_0.Oo_00.(control);
							if (obj2 != null)
							{
								return obj2;
							}
						}
						else if (control.Controls.Count > 0)
						{
							object obj2 = RuntimeHelpers.GetObjectValue(this.O.0oOO000_0.(control.Controls));
							if (obj2 != null)
							{
								return obj2;
							}
						}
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
			return null;
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x001A09B8 File Offset: 0x0019EBB8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Pane.Parent == null)
			{
				try
				{
					foreach (object obj in Application.OpenForms)
					{
						Form form = (Form)obj;
						if (form is ef)
						{
							ef ef = (ef)form;
							if (ef.Oo.__. != null && ef.Oo.__..Form == this)
							{
								ef.Close();
								break;
							}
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
				FormEventArgs formEventArgs = new FormEventArgs(this);
				string a_ = "AfterClose_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					formEventArgs
				}, true, this.mmname, false);
				this.O0_o_O.oOo. = null;
				if (this.Pane != null)
				{
					this.Pane.ToolTip1.Dispose();
					this.Pane.ToolTip1 = null;
					this.Pane.ErrorProvider1.Dispose();
					this.Pane.ErrorProvider1 = null;
					this.Pane.PrintPropExtender1.Clear();
					O_0_OoOoO.O__o0O__oO._.(this.Pane.Controls);
				}
				this.PrintSettings.Clear();
				this.PrintSettings = null;
				this.Pane.Controls.Clear();
				this.Pane.oO0_o_._. = null;
				this.Pane.PrintPropExtender1 = null;
				this.Pane.Dispose();
				this.Pane = null;
				this.O0_o_O.oOo..Clear();
				if (this.Timer != null)
				{
					this.Timer.Enabled = false;
					this.Timer.Dispose();
				}
			}
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x001A0B74 File Offset: 0x0019ED74
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.OO__0Oo.o0.)
			{
				this.OO__0Oo.o0. = true;
				Control control = O0_0_O__.oO.0oO_0O.(((Form)A_0).Controls);
				if (control != null)
				{
					if (control is O_OoO)
					{
						((O_OoO)control).SetReadOnlyProperty();
					}
					if (oooO0.O_0.Oo_00.(control) != null)
					{
						this.oOOoOo_o_O._O.(control, new EventArgs());
					}
					if (!(control is oo00o0o_00O))
					{
						O_0Oo_00o o_0Oo_00o = control as O_0Oo_00o;
					}
				}
				this.OOoo.o_.();
				this.o.o0oOo___0.();
			}
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x001A0BE8 File Offset: 0x0019EDE8
		private void <<EMPTY_NAME>>()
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
				Control control = (Control)this.ActiveControl;
				IL_15:
				num2 = 3;
				if (control == null)
				{
					goto IL_34;
				}
				IL_1A:
				num2 = 4;
				control.Enabled = false;
				IL_23:
				num2 = 5;
				control.Enabled = true;
				IL_2C:
				num2 = 6;
				control.Select();
				IL_34:
				goto IL_9F;
				IL_36:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_60:
				goto IL_94;
				IL_62:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_72:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_62;
			}
			IL_94:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_9F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x001A0CAC File Offset: 0x0019EEAC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Form form = (Form)A_0;
			Control control = O0_0_O__.oO.0oO_0O.(form.Controls);
			if (control is o0O0o0Oo && ((C1TextBox)control).ReadOnly)
			{
				form.SelectNextControl(control, true, false, true, true);
			}
			if (control != null)
			{
				if (control is C1FlexGrid)
				{
					C1FlexGrid c1FlexGrid = (C1FlexGrid)control;
					if (c1FlexGrid.Editor != null)
					{
						c1FlexGrid.FinishEditing();
					}
				}
				else if (control.DataBindings.Count > 0)
				{
					this.O0_0__0o._00o.(control);
				}
			}
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x001A0D2C File Offset: 0x0019EF2C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				this.OO__0Oo.o0. = false;
				IL_09:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_10:
				num = 3;
				this.ooO.0__.();
				IL_18:
				num = 4;
				Form form = (Form)A_0;
				IL_21:
				num = 5;
				form.Controls.Clear();
				IL_2E:
				num = 6;
				if (this.Pane == null || this.Pane.IsDisposed)
				{
					goto IL_5B;
				}
				IL_45:
				num = 7;
				this.Pane.Dispose();
				IL_52:
				num = 8;
				this.Pane = null;
				IL_5B:
				num = 9;
				if (!Main.O0.oOO00..CanFocus)
				{
					goto IL_78;
				}
				IL_6A:
				num = 10;
				Main.O0.oOO00..Focus();
				IL_78:
				goto IL_F3;
				IL_7A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_B4:
				goto IL_E8;
				IL_B6:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_C6:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_B6;
			}
			IL_E8:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_F3:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x001A0E44 File Offset: 0x0019F044
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Pane != null && this.Pane.FindForm() != null && !this.Pane.IsDisposed)
			{
				FormEventArgs formEventArgs = new FormEventArgs(this);
				string a_ = "TimerTick_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					formEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x001A0EBC File Offset: 0x0019F0BC
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			this.OO_0ooO0.0O_O_. = false;
			if (this.Pane != null)
			{
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						if (dataTable.Name.ToLower().StartsWith(this.Name.ToLower() + "_") && dataTable.O_.__o000.)
						{
							MessageBox.Show("正在加载数据的过程中，暂不能关闭窗口!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							A_1.Cancel = true;
							return;
						}
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				Form form = this.Pane.FindForm();
				if (form != null)
				{
					if (!form.ControlBox && Control.ModifierKeys == Keys.Alt)
					{
						this.OO_0ooO0.0O_O_. = true;
						A_1.Cancel = true;
						return;
					}
					if (this.ActiveControl != null)
					{
						Control control = (Control)this.ActiveControl;
						if (control.BaseControl is oO0__0Oo0)
						{
							oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)control.BaseControl;
							if (oO0__0Oo.Editor != null)
							{
								oO0__0Oo.FinishEditing();
								if (oO0__0Oo.Editor != null)
								{
									A_1.Cancel = true;
									this.OO_0ooO0.0O_O_. = true;
									return;
								}
							}
						}
						else
						{
							control.WriteValue();
						}
					}
					if (form != Main.O0.oOO00.)
					{
						FormEventArgs formEventArgs = new FormEventArgs(this);
						string a_ = "BeforeClose_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
						O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
						{
							formEventArgs
						}, false, this.mmname, false);
						if (this.o_oOOo0.O.)
						{
							A_1.Cancel = formEventArgs.Cancel;
							this.OO_0ooO0.0O_O_. = formEventArgs.Cancel;
						}
						if (!A_1.Cancel)
						{
							this.OO0O.O0__o.();
						}
					}
				}
			}
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x001A107C File Offset: 0x0019F27C
		internal void <<EMPTY_NAME>>(Control A_0, ControlTypeEnum A_1)
		{
			if (!(A_0 is oO0__0Oo0))
			{
				if (A_0 is CustomPictureBox)
				{
					A_0 = ((CustomPictureBox)A_0).PictureBox1;
					A_0.Tag = RuntimeHelpers.GetObjectValue(A_0.Parent.Tag);
				}
				if (A_0 is C1Chart)
				{
					A_0.Click += this.O0oO_.o0o_.;
					A_0.DoubleClick += this.O000._.;
					A_0.MouseHover += this.O_o.OO00.;
					A_0.MouseMove += this.O_O0o__oo.0oO.;
					A_0.MouseDown += this.OOo_o_o_.OOo.;
					A_0.MouseUp += this.OO.OO0oooo0.;
					((C1Chart)A_0).ShowTooltip += this.OO.OO0oooo0.;
				}
				else
				{
					A_0.Enter += this.oOOoOo_o_O._O.;
					A_0.Leave += this.oO_OooO_.0_Oo_.;
					A_0.Validating += this.O0_0__0o._00o.;
					A_0.KeyPress += this.O0___OOO._.;
					A_0.KeyDown += this.O_.00O0OoOOo.;
					A_0.KeyUp += this.O0___OOO._.;
					A_0.Click += this.O0O_0O.oOO_oO.;
					A_0.MouseClick += this.O.oo0o.;
					A_0.DoubleClick += this.O_00_.o0.;
					A_0.MouseEnter += this.o_0o_.0.;
					A_0.MouseLeave += this.o0O__._o0O.;
					A_0.MouseHover += this.ooo_.O.;
					A_0.MouseMove += this.oo_O.0O0Oo.;
					A_0.MouseDown += this.OO0oo.Oo0o0.;
					A_0.MouseUp += this.o_OO._O_.;
				}
				if (A_0 is C1TextBox)
				{
					A_0.LostFocus += this.ooO0O_O.0o.;
					C1TextBox c1TextBox = (C1TextBox)A_0;
					string a_ = "DataFormat_" + Conversions.ToString(A_0.Tag);
					if (this.O0___OOO._.(a_))
					{
						c1TextBox.DisplayFormat.FormatType = FormatTypeEnum.UseEvent;
						c1TextBox.Formatting += this.O0O_._o___OO__.;
					}
					a_ = "DataParse_" + Conversions.ToString(A_0.Tag);
					if (this.O0___OOO._.(a_))
					{
						c1TextBox.ParseInfo.FormatType = FormatTypeEnum.UseEvent;
						c1TextBox.ParseInfo.CustomFormat = "";
						c1TextBox.Parsing += this.O0O_._o___OO__.;
					}
				}
				if (A_0 is C1Label)
				{
					C1Label c1Label = (C1Label)A_0;
					string a_2 = "DataFormat_" + Conversions.ToString(A_0.Tag);
					if (this.O0___OOO._.(a_2))
					{
						c1Label.FormatType = FormatTypeEnum.UseEvent;
						c1Label.CustomFormat = "";
						c1Label.Formatting += this.O0O_._o___OO__.;
					}
				}
				if (A_0 is C1NumericEdit)
				{
					C1NumericEdit c1NumericEdit = (C1NumericEdit)A_0;
					c1NumericEdit.TextChanged += this.O00.0_o0.;
					c1NumericEdit.ValueChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is o0O0o0Oo)
				{
					o0O0o0Oo o0O0o0Oo = (o0O0o0Oo)A_0;
					o0O0o0Oo.TextChanged += this.O00.0_o0.;
					o0O0o0Oo.ValueChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is o00)
				{
					((o00)A_0).ValueChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is o_O00O____o0_)
				{
					((o_O00O____o0_)A_0).ValueChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is Ooo_0ooo_)
				{
					if (!(A_0 is oO_))
					{
						Ooo_0ooo_ ooo_0ooo_ = (Ooo_0ooo_)A_0;
						ooo_0ooo_.TextChanged += this.O00.0_o0.;
						ooo_0ooo_.ValueChanged += this.Ooo0_oOoOo.O.;
					}
				}
				else if (A_0 is CustomColorLabel)
				{
					((CustomColorLabel)A_0).BackColorChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is o0O0o0Oo)
				{
					o0O0o0Oo o0O0o0Oo2 = (o0O0o0Oo)A_0;
					o0O0o0Oo2.TextChanged += this.O00.0_o0.;
					o0O0o0Oo2.ValueChanged += this.Ooo0_oOoOo.O.;
				}
				else if (A_0 is OoOO_O__oo)
				{
					OoOO_O__oo ooOO_O__oo = (OoOO_O__oo)A_0;
					ooOO_O__oo.TextChanged += this.O00.0_o0.;
					ooOO_O__oo.ValueChanged += this.Ooo0_oOoOo.O.;
					ooOO_O__oo.UpDownButtonClick += this.O0_0__0o._00o.;
					ooOO_O__oo.ModalButtonClick += this.OOo0_._0O.;
				}
				else if (A_0 is oo00o0o_00O)
				{
					oo00o0o_00O oo00o0o_00O = (oo00o0o_00O)A_0;
					oo00o0o_00O.o.__O0.(true);
					oo00o0o_00O.TextChanged += this.O00.0_o0.;
					oo00o0o_00O.ValueChanged += this.Ooo0_oOoOo.O.;
					oo00o0o_00O.O_0OOOoo___o.o.(new oo00o0o_00O.oOO0o0___(this.o.oOo_.));
					oo00o0o_00O.ooo_o._0O_0o0. = this;
				}
				else if (A_0 is O_0Oo_00o)
				{
					O_0Oo_00o o_0Oo_00o = (O_0Oo_00o)A_0;
					o_0Oo_00o.oOOo.o.(true);
					o_0Oo_00o.TextChanged += this.O00.0_o0.;
					o_0Oo_00o.ValueChanged += this.Ooo0_oOoOo.O.;
					o_0Oo_00o.Ooo__0.__.(new O_0Oo_00o.OOoO(this.o.oOo_.));
					o_0Oo_00o.Ooo__0.__.(new O_0Oo_00o.O_0_O0_oO(this.O0___OOO._.));
				}
				else if (A_0 is CustomCheckedListBox)
				{
					CustomCheckedListBox customCheckedListBox = (CustomCheckedListBox)A_0;
					customCheckedListBox.FormattingEnabled = true;
					customCheckedListBox.SelectedIndexChanged += this.o.oOo_.;
					customCheckedListBox.Format += this.O0___OOO._.;
					customCheckedListBox.ItemCheck += this.O_.00O0OoOOo.;
				}
				else if (A_0 is CustomListBox)
				{
					CustomListBox customListBox = (CustomListBox)A_0;
					customListBox.FormattingEnabled = true;
					customListBox.SelectedIndexChanged += this.o.oOo_.;
					customListBox.o_O.OoO_. = this;
				}
				else if (A_0 is CustomCheckBox)
				{
					((CheckBox)A_0).CheckedChanged += this.Oo.Oo0oooo0_.;
				}
				else if (A_0 is O0o0oOooOo_)
				{
					((O0o0oOooOo_)A_0).CheckedChanged += this.Oo.Oo0oooo0_.;
				}
				else if (A_0 is SplitContainer)
				{
					((SplitContainer)A_0).SplitterMoved += this.o0.o_0O_.;
				}
				else if (A_0 is C1DockingTab)
				{
					C1DockingTab c1DockingTab = (C1DockingTab)A_0;
					c1DockingTab.SelectedIndexChanged += this.o.oOo_.;
					c1DockingTab.SelectedIndexChanging += this.oo_o.0o.;
				}
				else if (A_0 is oo_0oo00_)
				{
					((oo_0oo00_)A_0).SelectedPanelChanged += this.o.oOo_.;
				}
				else if (A_0 is TreeView)
				{
					TreeView treeView = (TreeView)A_0;
					if (!(A_0 is o__OO__O0_ooO) && !(A_0 is O00_0o0) && !(A_0 is o_0O0O_o_))
					{
						treeView.AfterSelect += this.o0Oo00O._o_0.;
						treeView.AfterLabelEdit += this.o0oooO0Ooo.o.;
						treeView.BeforeLabelEdit += this.oo0.OoOoo.;
						treeView.AfterCheck += this.ooO_O0.OOOoo_.;
						treeView.BeforeSelect += this.o_Oo0o.OOOO.;
						treeView.AfterExpand += this.OO_Oo0.O.;
						treeView.AfterCollapse += this.Oo___.o.;
						treeView.BeforeExpand += this.oo0.OoOoo.;
						treeView.NodeMouseClick += this.o_OO._O_.;
						treeView.NodeMouseDoubleClick += this.O.o0O_O.;
						treeView.NodeMouseHover += this.O.o0O_O.;
					}
				}
				else if (A_0 is O0o__o_0O_)
				{
					ListView listView = (ListView)A_0;
					listView.RetrieveVirtualItem += this.O0Ooo.ooo.;
					listView.CacheVirtualItems += this.Oo0._0o.;
					listView.ItemActivate += this.Oo0O00_o000_.0.;
					listView.BeforeLabelEdit += this.Oo0._0o.;
					listView.AfterLabelEdit += this.o0oooO0Ooo.o.;
					listView.ItemSelectionChanged += this.O0___OOO._.;
					listView.ItemCheck += this.ooO0O_O.0o.;
					listView.ItemChecked += this.ooO0O_O.0o.;
					listView.DrawSubItem += this.O0O_._o___OO__.;
					listView.DrawColumnHeader += this.O0O_._o___OO__.;
				}
				else if (A_0 is C1TopicBar)
				{
					C1TopicBar c1TopicBar = (C1TopicBar)A_0;
					c1TopicBar.LinkClick += this.O0_0__0o._00o.;
					c1TopicBar.PageCollapsed += this.o0.o0oOO.;
					c1TopicBar.PageExpanded += this.oo_o.0o.;
				}
				else if (A_0 is MonthCalendar)
				{
					MonthCalendar monthCalendar = (MonthCalendar)A_0;
					monthCalendar.DateChanged += this.OO._oo_.;
					monthCalendar.DateSelected += this.O0O_._o___OO__.;
				}
				else if (A_0 is O0_00_OO)
				{
					((O0_00_OO)A_0).Scroll += this.OOo0OO0Ooo.o.;
				}
				else if (A_0 is Panel)
				{
					((Panel)A_0).Scroll += this.Oo.__00.;
				}
				else if (A_0 is GanttView)
				{
					GanttView ganttView = (GanttView)A_0;
					((ToolStrip)ganttView.Controls[4]).ItemClicked += this.o0o.00OO.;
					ganttView.AfterEditTask += this.o0Oo00O._o_0.;
					ganttView.BeforeEditTask += this.OO_Oo0.O.;
					ganttView.BeforeAddTask += this.o0oooO0Ooo.o.;
					ganttView.BeforeRemoveTask += this.Oo0._0o.;
					ganttView.TaskBarTooltip += this.oo_o.0o.;
					ganttView.BeforeMoveTasks += this.oo0.OoOoo.;
					ganttView.TaskBarClick += this.oo_o.0o.;
					ganttView.PaintDay += this.O.o0O_O.;
					ganttView.SelectedIndexChanged += this.ooo_0_0o_.0O0.;
				}
				else if (A_0 is GeoMap)
				{
					GeoMap geoMap = (GeoMap)A_0;
					geoMap.ZoomChanged += this.O0.___OOoo0oO.;
					geoMap.CenterChanged += this.oO_O.0O0.;
				}
				else if (A_0 is WebViewer)
				{
					WebViewer webViewer = (WebViewer)A_0;
					webViewer.CoreWebView2InitializationCompleted += this.O0_0__0o._00o.;
					webViewer.ZoomFactorChanged += this.oOo.___0.;
				}
				if (!Form.b && o00O_O.O_o_O0000.O0_o.() >= 0.98)
				{
					Form.b = true;
					new Thread(new ThreadStart(O00O0_oo_.O__o00o0.Ooo..O0.ooO_00oo0oo.))
					{
						IsBackground = true
					}.Start();
				}
			}
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x001A1B54 File Offset: 0x0019FD54
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Pane.oO0_o_._. != null)
			{
				if (this.Pane.oO0_o_._..FindForm() != null)
				{
					this.Pane.ErrorProvider1.SetError(this.Pane.oO0_o_._., this.Pane.oO0_o_._.);
				}
				this.Pane.oO0_o_._. = null;
				this.Pane.oO0_o_._. = null;
			}
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "Enter_" + Conversions.ToString(control.Tag);
			if (control.FindForm() != null)
			{
				this.ooo_O_.o0OO_o0. = control.Name;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
				{
					a_ = "Enter_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlEventArgs
					}, false, this.mmname, false);
				}
			}
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x001A1C80 File Offset: 0x0019FE80
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Control control = (Control)A_0;
				IL_10:
				num2 = 3;
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				IL_1B:
				num2 = 4;
				string a_ = "Leave_" + Conversions.ToString(control.Tag);
				IL_34:
				num2 = 5;
				if (control.FindForm() == null)
				{
					goto IL_302;
				}
				IL_41:
				num2 = 7;
				if (control.DataBindings.Count <= 0)
				{
					goto IL_267;
				}
				IL_54:
				num2 = 8;
				if (!(control is C1TextBox))
				{
					goto IL_1F0;
				}
				IL_61:
				num2 = 9;
				if (!((C1TextBox)control).UpdateValueWithCurrentText())
				{
					goto IL_215;
				}
				IL_74:
				num2 = 10;
				Binding binding = control.DataBindings[0];
				IL_85:
				num2 = 11;
				bool flag = false;
				IL_8B:
				num2 = 12;
				if (!(binding.DataSource is OOOoO__0_o0))
				{
					goto IL_1DD;
				}
				IL_9F:
				num2 = 13;
				string text = ((OOOoO__0_o0)binding.DataSource).oo0O.oo_O0__O.();
				IL_B5:
				num2 = 14;
				if (!OO_00oOO.Tables.get_Contains(text))
				{
					goto IL_1DD;
				}
				IL_C9:
				num2 = 15;
				if (!OO_00oOO.Tables[text].IsCopy && !OO_00oOO.Tables[text].IsRelation)
				{
					goto IL_1DD;
				}
				IL_F5:
				num2 = 16;
				control.DataBindings.Remove(binding);
				IL_105:
				num2 = 17;
				string bindingField = binding.BindingMemberInfo.BindingField;
				IL_11A:
				num2 = 18;
				int num3 = text.Length - text.Replace(".", "").Length;
				IL_13D:
				num2 = 19;
				int num4 = OO_00oOO.Tables[text].Position;
				IL_153:
				num2 = 20;
				if (OO_00oOO.Tables[text].Current == null)
				{
					goto IL_194;
				}
				IL_169:
				num2 = 21;
				OO_00oOO.Tables[text].Current[bindingField] = RuntimeHelpers.GetObjectValue(((C1TextBox)control).Value);
				IL_194:
				num2 = 22;
				control.DataBindings.Add(binding);
				IL_1A4:
				num2 = 23;
				flag = true;
				IL_1AA:
				num2 = 24;
				if (num3 < 2 || OO_00oOO.Tables[text].Position == num4)
				{
					goto IL_1DD;
				}
				IL_1C7:
				num2 = 25;
				OO_00oOO.Tables[text].Position = num4;
				IL_1DD:
				num2 = 26;
				if (flag)
				{
					goto IL_215;
				}
				IL_1E4:
				num2 = 27;
				this.O0_0__0o._00o.(control);
				goto IL_215;
				IL_1F0:
				num2 = 29;
				if (control.DataBindings.Count <= 0)
				{
					goto IL_215;
				}
				IL_201:
				num2 = 30;
				control.DataBindings[0].WriteValue();
				IL_215:
				num2 = 31;
				if (control.DataBindings[0].BindingManagerBase.Position < 0)
				{
					goto IL_267;
				}
				IL_231:
				num2 = 32;
				object objectValue = RuntimeHelpers.GetObjectValue(control.DataBindings[0].BindingManagerBase.Current);
				IL_251:
				num2 = 33;
				if (objectValue == null)
				{
					goto IL_267;
				}
				IL_258:
				num2 = 34;
				((DataRowView)objectValue).EndEdit();
				IL_267:
				num2 = 35;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				IL_29B:
				num2 = 36;
				if (control.Disposing || control.IsDisposed)
				{
					goto IL_302;
				}
				IL_2AE:
				num2 = 38;
				if (controlEventArgs.Cancel)
				{
					goto IL_302;
				}
				IL_2BA:
				num2 = 39;
				a_ = "Leave_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				IL_2DE:
				num2 = 40;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
				IL_302:
				goto IL_3F8;
				IL_307:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_3B9:
				goto IL_3ED;
				IL_3BB:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3CB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3BB;
			}
			IL_3ED:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3F8:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x001A20AC File Offset: 0x001A02AC
		private void <<EMPTY_NAME>>(object A_0, CancelEventArgs A_1)
		{
			this.Pane.oO0_o_._. = null;
			this.Pane.oO0_o_._. = null;
			Control control = (Control)A_0;
			if (control is C1TextBox && !((C1TextBox)control).UpdateValueWithCurrentText())
			{
				A_1.Cancel = true;
				return;
			}
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "Validating_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!controlEventArgs.Cancel)
			{
				a_ = "Validating_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
			A_1.Cancel = controlEventArgs.Cancel;
			O_0_OoOoO.o00._o.(control);
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x001A219C File Offset: 0x001A039C
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlKeyPressEventArgs controlKeyPressEventArgs = new ControlKeyPressEventArgs(control, this, Conversions.ToString(A_1.KeyChar));
			string a_ = "KeyPress_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlKeyPressEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed && !controlKeyPressEventArgs.Cancel)
			{
				a_ = "KeyPress_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlKeyPressEventArgs
				}, false, this.mmname, false);
			}
			A_1.KeyChar = controlKeyPressEventArgs.KeyChar[0];
			A_1.Handled = controlKeyPressEventArgs.Cancel;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x001A2280 File Offset: 0x001A0480
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlKeyEventArgs controlKeyEventArgs = new ControlKeyEventArgs(control, this, A_1.KeyData);
			controlKeyEventArgs.Cancel = A_1.Handled;
			string a_ = "KeyDown_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlKeyEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (control.Disposing || control.IsDisposed)
			{
				A_1.Handled = true;
				return;
			}
			if (!controlKeyEventArgs.Cancel)
			{
				a_ = "KeyDown_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlKeyEventArgs
				}, false, this.mmname, false);
			}
			A_1.Handled = controlKeyEventArgs.Cancel;
			if (A_1.Handled)
			{
				A_1.SuppressKeyPress = true;
				return;
			}
			if (!(control is O0o__o_0O_) && A_1.KeyCode == Keys.Return && !A_1.Control && !A_1.Alt && !A_1.Shift)
			{
				if (control is Ooo_0ooo_)
				{
					if (((Ooo_0ooo_)control).Multiline)
					{
						return;
					}
				}
				else if (control is Button)
				{
					return;
				}
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
				SendKeys.Send("{TAB}");
			}
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x001A23D0 File Offset: 0x001A05D0
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlKeyEventArgs controlKeyEventArgs = new ControlKeyEventArgs(control, this, A_1.KeyData);
			string a_ = "KeyUp_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlKeyEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed && !controlKeyEventArgs.Cancel)
			{
				a_ = "KeyUp_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlKeyEventArgs
				}, false, this.mmname, false);
			}
			A_1.Handled = controlKeyEventArgs.Cancel;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x001A249C File Offset: 0x001A069C
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				Control control = (Control)A_0;
				if (Operators.CompareString(this.o.__0_O., control.Tag.ToString(), true) != 0)
				{
					this.o.__0_O. = control.Tag.ToString();
					ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
					string a_ = "Click_" + Conversions.ToString(control.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlEventArgs
					}, false, this.mmname + "," + control.Name, false);
					if (!control.Disposing && !control.IsDisposed)
					{
						if (!controlEventArgs.Cancel)
						{
							a_ = "Click_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
							O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
							{
								controlEventArgs
							}, false, this.mmname, false);
						}
					}
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o.__0_O. = null;
			}
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x001A25C4 File Offset: 0x001A07C4
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "ZoomChanged_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x001A2628 File Offset: 0x001A0828
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "CenterChanged_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x001A268C File Offset: 0x001A088C
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			try
			{
				Control control = (Control)A_0;
				if (Operators.CompareString(this.o.__0_O., control.Tag.ToString(), true) != 0)
				{
					this.o.__0_O. = control.Tag.ToString();
					ControlMouseEventArgs controlMouseEventArgs = new ControlMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
					string a_ = "MouseClick_" + Conversions.ToString(control.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlMouseEventArgs
					}, false, this.mmname + "," + control.Name, false);
					if (!control.Disposing && !control.IsDisposed)
					{
						if (!controlMouseEventArgs.Cancel)
						{
							a_ = "MouseClick_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
							O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
							{
								controlMouseEventArgs
							}, false, this.mmname, false);
						}
					}
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o.__0_O. = null;
			}
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x001A27EC File Offset: 0x001A09EC
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			try
			{
				Control control = (Control)A_0;
				if (Operators.CompareString(this.o.__0_O., control.Tag.ToString(), true) != 0)
				{
					this.o.__0_O. = control.Tag.ToString();
					ChartEventArgs chartEventArgs = new ChartEventArgs(control, this);
					string a_ = "ChartClick_" + Conversions.ToString(control.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						chartEventArgs
					}, false, this.mmname + "," + control.Name, false);
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o.__0_O. = null;
			}
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x001A28BC File Offset: 0x001A0ABC
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "Click_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
			{
				a_ = "Click_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x001A2974 File Offset: 0x001A0B74
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "DoubleClick_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
			{
				a_ = "DoubleClick_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x001A2A2C File Offset: 0x001A0C2C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ChartEventArgs chartEventArgs = new ChartEventArgs(control, this);
			string a_ = "ChartDoubleClick_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x001A2A90 File Offset: 0x001A0C90
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "MouseEnter_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!controlEventArgs.Cancel)
			{
				a_ = "MouseEnter_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x001A2B38 File Offset: 0x001A0D38
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "MouseLeave_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!controlEventArgs.Cancel)
			{
				a_ = "MouseLeave_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x001A2BE0 File Offset: 0x001A0DE0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "MouseHover_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!controlEventArgs.Cancel)
			{
				a_ = "MouseHover_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x001A2C88 File Offset: 0x001A0E88
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ChartEventArgs chartEventArgs = new ChartEventArgs(control, this);
			string a_ = "ChartMouseHover_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x001A2CEC File Offset: 0x001A0EEC
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlMouseEventArgs controlMouseEventArgs = new ControlMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "MouseMove_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed)
			{
				a_ = "MouseMove_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlMouseEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x001A2DBC File Offset: 0x001A0FBC
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ChartMouseEventArgs chartMouseEventArgs = new ChartMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "ChartMouseMove_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x001A2E3C File Offset: 0x001A103C
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control is TreeView && !(control is o__OO__O0_ooO) && !(control is O00_0o0))
			{
				TreeView treeView = (TreeView)control;
				if (treeView.GetNodeAt(A_1.X, A_1.Y) != null)
				{
					treeView.SelectedNode = treeView.GetNodeAt(A_1.X, A_1.Y);
				}
			}
			ControlMouseEventArgs controlMouseEventArgs = new ControlMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "MouseDown_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed)
			{
				a_ = "MouseDown_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlMouseEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x001A2F58 File Offset: 0x001A1158
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ChartMouseEventArgs chartMouseEventArgs = new ChartMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "ChartMouseDown_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x001A2FD8 File Offset: 0x001A11D8
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlMouseEventArgs controlMouseEventArgs = new ControlMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "MouseUp_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
			if (!control.Disposing && !control.IsDisposed)
			{
				a_ = "MouseUp_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlMouseEventArgs
				}, false, this.mmname, false);
			}
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x001A30A8 File Offset: 0x001A12A8
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ChartMouseEventArgs chartMouseEventArgs = new ChartMouseEventArgs(control, A_1.Button, A_1.Clicks, A_1.X, A_1.Y, A_1.Delta, this);
			string a_ = "ChartMouseUp_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartMouseEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x001A3128 File Offset: 0x001A1328
		private void <<EMPTY_NAME>>(object A_0, ShowTooltipEventArgs A_1)
		{
			ChartDataSeries chartDataSeries = (ChartDataSeries)A_0;
			C1Chart c1Chart = null;
			try
			{
				foreach (Control control in this.Controls)
				{
					if (control is Chart)
					{
						C1Chart c1Chart2 = (C1Chart)control.BaseControl;
						if (c1Chart2.ChartGroups[0] == chartDataSeries.Group || c1Chart2.ChartGroups[1] == chartDataSeries.Group)
						{
							c1Chart = c1Chart2;
							break;
						}
					}
				}
			}
			finally
			{
				IEnumerator<Control> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			ChartToolTipEventArgs chartToolTipEventArgs = new ChartToolTipEventArgs(c1Chart, this, A_1);
			string a_ = "ChartShowTooltip_" + Conversions.ToString(c1Chart.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				chartToolTipEventArgs
			}, false, this.mmname + "," + c1Chart.Name, false);
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x001A3214 File Offset: 0x001A1414
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				this.oOOo0OOO_o_.O0. = control;
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "TextChanged_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
				{
					a_ = "TextChanged_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlEventArgs
					}, false, this.mmname, false);
				}
				this.oOOo0OOO_o_.O0. = null;
			}
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x001A32E8 File Offset: 0x001A14E8
		private bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (this.O0_o_O.oOo. == null)
			{
				result = false;
			}
			else
			{
				A_0 = OooOOo.o_o_.O_.(A_0);
				result = (this.O0_o_O.oOo..GetType("UserCode").GetMethod(A_0) != null);
			}
			return result;
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x001A3324 File Offset: 0x001A1524
		private void <<EMPTY_NAME>>(object A_0, FormatEventArgs A_1)
		{
			Control control = (Control)A_0;
			FormattingEventArgs formattingEventArgs = new FormattingEventArgs(control, this, A_1);
			string a_ = "DataFormat_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				formattingEventArgs
			}, true, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x001A3388 File Offset: 0x001A1588
		private void <<EMPTY_NAME>>(object A_0, ParseEventArgs A_1)
		{
			Control control = (Control)A_0;
			ParsingEventArgs parsingEventArgs = new ParsingEventArgs(control, this, A_1);
			string a_ = "DataParse_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				parsingEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x001A33EC File Offset: 0x001A15EC
		private void <<EMPTY_NAME>>(object A_0, ScrollEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "AfterScroll_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x001A3458 File Offset: 0x001A1658
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				if (control.DataBindings.Count > 0 && control.DataBindings[0].BindingManagerBase.Count > 0)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(control.DataBindings[0].BindingManagerBase.Current);
					if (objectValue is DataRowView)
					{
						DataRow row = ((DataRowView)objectValue).Row;
						string bindingField = control.DataBindings[0].BindingMemberInfo.BindingField;
						if (control is C1TextBox)
						{
							C1TextBox c1TextBox = (C1TextBox)control;
							if (Operators.CompareString(row[bindingField].ToString(), c1TextBox.Text, true) != 0)
							{
								c1TextBox.UpdateValueWithCurrentText();
								control.DataBindings[0].WriteValue();
								((DataRowView)objectValue).Row.EndEdit();
							}
						}
					}
				}
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "SelectedIndexChanged_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x001A3594 File Offset: 0x001A1794
		private void <<EMPTY_NAME>>(object A_0, SelectedIndexChangingEventArgs A_1)
		{
			Control control = (Control)A_0;
			TabPageChangingEventArgs tabPageChangingEventArgs = new TabPageChangingEventArgs(control, this, A_1);
			string a_ = "SelectedIndexChanging_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				tabPageChangingEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x001A35F8 File Offset: 0x001A17F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "SelectionChangeCommitted_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x001A3664 File Offset: 0x001A1864
		private void <<EMPTY_NAME>>(object A_0, ListControlConvertEventArgs A_1)
		{
			if (A_1.ListItem is DataRowView)
			{
				Control control = (Control)A_0;
				ListItemFormatEventArgs listItemFormatEventArgs = new ListItemFormatEventArgs(control, this, (DataRowView)A_1.ListItem);
				string a_ = "ListItemFormat_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					listItemFormatEventArgs
				}, false, this.mmname + "," + control.Name, false);
				if (Operators.CompareString(listItemFormatEventArgs.Text, "", true) > 0)
				{
					A_1.Value = listItemFormatEventArgs.Text;
				}
			}
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x001A3700 File Offset: 0x001A1900
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				if (control.DataBindings.Count > 0 && control.Focused)
				{
					control.DataBindings[0].WriteValue();
				}
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "CheckedChanged_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
				{
					a_ = "CheckedChanged_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlEventArgs
					}, false, this.mmname, false);
				}
			}
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x001A37EC File Offset: 0x001A19EC
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				ItemCheckEventArgs itemCheckEventArgs = new ItemCheckEventArgs(control, this, A_1);
				string a_ = "ItemCheck_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					itemCheckEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x001A3858 File Offset: 0x001A1A58
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				this.oOOo0OOO_o_.O0. = control;
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "ValueChanged_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				if (!control.Disposing && !control.IsDisposed && !controlEventArgs.Cancel)
				{
					a_ = "ValueChanged_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						controlEventArgs
					}, false, this.mmname, false);
				}
				this.oOOo0OOO_o_.O0. = null;
			}
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x001A392C File Offset: 0x001A1B2C
		private void <<EMPTY_NAME>>(object A_0, SplitterEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "SplitterMoved_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x001A3998 File Offset: 0x001A1B98
		private void <<EMPTY_NAME>>(object A_0, NodeLabelEditEventArgs A_1)
		{
			((TreeView)A_0).LabelEdit = false;
			if (A_1.Label != null)
			{
				Control control = (Control)A_0;
				TreeNodeEditEventArgs treeNodeEditEventArgs = new TreeNodeEditEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node), A_1.Label);
				string a_ = "AfterEditNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeNodeEditEventArgs
				}, false, this.mmname + "," + control.Name, false);
				A_1.CancelEdit = treeNodeEditEventArgs.Cancel;
			}
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x001A3A30 File Offset: 0x001A1C30
		private void <<EMPTY_NAME>>(object A_0, NodeLabelEditEventArgs A_1)
		{
			Control control = (Control)A_0;
			TreeNodeEditEventArgs treeNodeEditEventArgs = new TreeNodeEditEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node), A_1.Label);
			string a_ = "BeforeEditNode_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				treeNodeEditEventArgs
			}, false, this.mmname + "," + control.Name, false);
			A_1.CancelEdit = treeNodeEditEventArgs.Cancel;
			if (treeNodeEditEventArgs.Cancel)
			{
				TreeView treeView = (TreeView)A_0;
				treeView.SelectedNode.EndEdit(true);
				treeView.LabelEdit = false;
			}
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x001A3AD8 File Offset: 0x001A1CD8
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
				string a_ = "AfterSelectNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeViewEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x001A3B54 File Offset: 0x001A1D54
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
				string a_ = "AfterExpandNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeViewEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x001A3BD0 File Offset: 0x001A1DD0
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
				string a_ = "AfterCollapseNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeViewEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x001A3C4C File Offset: 0x001A1E4C
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				Oo_ooO0O oo_ooO0O = (Oo_ooO0O)A_0;
				if (!((A_1.Action != TreeViewAction.ByKeyboard && A_1.Action != TreeViewAction.ByMouse) & !oo_ooO0O.oO0_.oo_o.()))
				{
					TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
					string a_ = "AfterCheckNode_" + Conversions.ToString(control.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						treeViewEventArgs
					}, false, this.mmname + "," + control.Name, false);
				}
			}
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x001A3CF4 File Offset: 0x001A1EF4
		private void <<EMPTY_NAME>>(object A_0, TreeViewCancelEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				TreeView treeView = (TreeView)A_0;
				TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
				string a_ = "BeforeSelectNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeViewEventArgs
				}, false, this.mmname + "," + control.Name, false);
				A_1.Cancel = treeViewEventArgs.Cancel;
			}
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x001A3D80 File Offset: 0x001A1F80
		private void <<EMPTY_NAME>>(object A_0, TreeViewCancelEventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
				string a_ = "BeforeExpandNode_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					treeViewEventArgs
				}, false, this.mmname + "," + control.Name, false);
				A_1.Cancel = treeViewEventArgs.Cancel;
			}
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x001A3E08 File Offset: 0x001A2008
		private void <<EMPTY_NAME>>(object A_0, TreeNodeMouseClickEventArgs A_1)
		{
			try
			{
				TreeView treeView = (TreeView)A_0;
				if (treeView.HitTest(A_1.X, A_1.Y).Location == TreeViewHitTestLocations.Label || treeView.HitTest(A_1.X, A_1.Y).Location == TreeViewHitTestLocations.Image)
				{
					Control control = (Control)A_0;
					if (Operators.CompareString(this.o.__0_O., control.Tag.ToString(), true) != 0)
					{
						this.o.__0_O. = control.Tag.ToString();
						TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
						string a_ = "NodeMouseClick_" + Conversions.ToString(control.Tag);
						O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
						{
							treeViewEventArgs
						}, false, this.mmname + "," + control.Name, false);
					}
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o.__0_O. = null;
			}
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x001A3F2C File Offset: 0x001A212C
		private void <<EMPTY_NAME>>(object A_0, TreeNodeMouseClickEventArgs A_1)
		{
			Control control = (Control)A_0;
			TreeView treeView = (TreeView)control;
			TreeNode treeNode;
			if (treeView.SelectedNode != null)
			{
				treeNode = treeView.SelectedNode;
			}
			else
			{
				treeNode = A_1.Node;
			}
			TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)treeNode));
			string a_ = "NodeMouseDoubleClick_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				treeViewEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x001A3FC0 File Offset: 0x001A21C0
		private void <<EMPTY_NAME>>(object A_0, TreeNodeMouseHoverEventArgs A_1)
		{
			Control control = (Control)A_0;
			TreeViewEventArgs treeViewEventArgs = new TreeViewEventArgs(control, this, new TreeNode((oOOoO_)A_1.Node));
			string a_ = "NodeMouseHover_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				treeViewEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x001A4034 File Offset: 0x001A2234
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarClickEventArgs A_1)
		{
			try
			{
				Control control = (Control)A_0;
				if (Operators.CompareString(this.o.__0_O., control.Tag.ToString(), true) != 0)
				{
					this.o.__0_O. = control.Tag.ToString();
					TopicLinkEventArgs topicLinkEventArgs = new TopicLinkEventArgs(control, this, A_1);
					string a_ = "TopicLinkClick_" + Conversions.ToString(control.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
					{
						topicLinkEventArgs
					}, false, this.mmname + "," + control.Name, false);
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				this.o.__0_O. = null;
			}
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x001A4104 File Offset: 0x001A2304
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarPageEventArgs A_1)
		{
			Control control = (Control)A_0;
			TopicPageEventArgs topicPageEventArgs = new TopicPageEventArgs(control, this, A_1);
			string a_ = "TopicPageCollapsed_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				topicPageEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x001A4168 File Offset: 0x001A2368
		private void <<EMPTY_NAME>>(object A_0, C1TopicBarPageEventArgs A_1)
		{
			Control control = (Control)A_0;
			TopicPageEventArgs topicPageEventArgs = new TopicPageEventArgs(control, this, A_1);
			string a_ = "TopicPageExpanded_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				topicPageEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x001A41CC File Offset: 0x001A23CC
		private void <<EMPTY_NAME>>(object A_0, UpDownButtonClickEventArgs A_1)
		{
			Control control = (Control)A_0;
			UpDownButtonClickEventArgs upDownButtonClickEventArgs = new UpDownButtonClickEventArgs(control, this, A_1.Delta);
			string a_ = "UpDownButtonClick_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				upDownButtonClickEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x001A4234 File Offset: 0x001A2434
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
			string a_ = "ModalButtonClick_" + Conversions.ToString(control.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + control.Name, false);
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x001A4298 File Offset: 0x001A2498
		private void <<EMPTY_NAME>>(object A_0, DateRangeEventArgs A_1)
		{
			MonthCalendar monthCalendar = (MonthCalendar)A_0;
			monthCalendar.SelectionEnd = monthCalendar.SelectionStart;
			ControlEventArgs controlEventArgs = new ControlEventArgs(monthCalendar, this);
			string a_ = "DateChanged_" + Conversions.ToString(monthCalendar.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + monthCalendar.Name, false);
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x001A4308 File Offset: 0x001A2508
		private void <<EMPTY_NAME>>(object A_0, DateRangeEventArgs A_1)
		{
			MonthCalendar monthCalendar = (MonthCalendar)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(monthCalendar, this);
			string a_ = "DateSelected_" + Conversions.ToString(monthCalendar.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + monthCalendar.Name, false);
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x001A436C File Offset: 0x001A256C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Control control = (Control)A_0;
			if (control.FindForm() != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "Scroll_" + Conversions.ToString(control.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06003C46 RID: 15430 RVA: 0x001A43D5 File Offset: 0x001A25D5
		public string Name
		{
			get
			{
				return this.oOOo0OOO_o_.O0.["Name"].ToString();
			}
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x001A43EC File Offset: 0x001A25EC
		private void <<EMPTY_NAME>>(object A_0, LabelEditEventArgs A_1)
		{
			if (A_1.Label == null)
			{
				A_1.CancelEdit = true;
				return;
			}
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ListViewEditEventArgs listViewEditEventArgs = new ListViewEditEventArgs(o0o__o_0O_, this, new ListViewRow(o0o__o_0O_.Items[A_1.Item]), A_1.Label);
			string a_ = "AfterEdit_" + Conversions.ToString(o0o__o_0O_.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				listViewEditEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
			if (listViewEditEventArgs.Cancel)
			{
				A_1.CancelEdit = true;
			}
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x001A4488 File Offset: 0x001A2688
		private void <<EMPTY_NAME>>(object A_0, LabelEditEventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ListViewEditEventArgs listViewEditEventArgs = new ListViewEditEventArgs(o0o__o_0O_, this, new ListViewRow(o0o__o_0O_.Items[A_1.Item]), A_1.Label);
			string a_ = "BeforeEdit_" + Conversions.ToString(o0o__o_0O_.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				listViewEditEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
			if (listViewEditEventArgs.Cancel)
			{
				A_1.CancelEdit = true;
			}
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x001A4514 File Offset: 0x001A2714
		private void <<EMPTY_NAME>>(object A_0, RetrieveVirtualItemEventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			this.O0O_._o___OO__.(o0o__o_0O_, A_1.ItemIndex);
			A_1.Item = o0o__o_0O_.OO.0O.[A_1.ItemIndex].BaseItem;
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x001A4554 File Offset: 0x001A2754
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(o0o__o_0O_, this);
			string a_ = "RowActivate_" + Conversions.ToString(o0o__o_0O_.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x001A45B8 File Offset: 0x001A27B8
		private void <<EMPTY_NAME>>(object A_0, ListViewItemSelectionChangedEventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ListViewRowEventArgs listViewRowEventArgs = new ListViewRowEventArgs(o0o__o_0O_, this, new ListViewRow(A_1.Item), A_1.ItemIndex);
			string a_ = "RowSelectionChanged_" + Conversions.ToString(o0o__o_0O_.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				listViewRowEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x001A462C File Offset: 0x001A282C
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			if (A_1.NewValue != A_1.CurrentValue)
			{
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
				ListViewRowEventArgs listViewRowEventArgs = new ListViewRowEventArgs(o0o__o_0O_, this, new ListViewRow(o0o__o_0O_.Items[A_1.Index]), A_1.Index);
				string a_ = "RowChecking_" + Conversions.ToString(o0o__o_0O_.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					listViewRowEventArgs
				}, false, this.mmname + "," + o0o__o_0O_.Name, false);
				if (listViewRowEventArgs.Cancel)
				{
					A_1.NewValue = A_1.CurrentValue;
				}
			}
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x001A46D0 File Offset: 0x001A28D0
		private void <<EMPTY_NAME>>(object A_0, ItemCheckedEventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ListViewRowEventArgs listViewRowEventArgs = new ListViewRowEventArgs(o0o__o_0O_, this, new ListViewRow(A_1.Item), A_1.Item.Index);
			string a_ = "RowChecked_" + Conversions.ToString(o0o__o_0O_.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				listViewRowEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x001A4748 File Offset: 0x001A2948
		private void <<EMPTY_NAME>>(object A_0, DrawListViewSubItemEventArgs A_1)
		{
			O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_0;
			ListViewRow a_ = new ListViewRow(A_1.Item);
			ListViewColumn a_2 = new ListViewColumn(A_1.Header);
			ListViewDrawCellEventArgs listViewDrawCellEventArgs = new ListViewDrawCellEventArgs(o0o__o_0O_, this, a_, a_2, A_1);
			string a_3 = "DrawViewCell_" + Conversions.ToString(o0o__o_0O_.Tag);
			A_1.DrawDefault = true;
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_3, new object[]
			{
				listViewDrawCellEventArgs
			}, false, this.mmname + "," + o0o__o_0O_.Name, false);
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x001A47D0 File Offset: 0x001A29D0
		private void <<EMPTY_NAME>>(object A_0, C1.Win.C1Gauge.ItemEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemEventArgs gaugeItemEventArgs = new GaugeItemEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemClick_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x001A4838 File Offset: 0x001A2A38
		private void <<EMPTY_NAME>>(object A_0, C1.Win.C1Gauge.ItemEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemEventArgs gaugeItemEventArgs = new GaugeItemEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemDoubleClick_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x001A48A0 File Offset: 0x001A2AA0
		private void <<EMPTY_NAME>>(object A_0, C1.Win.C1Gauge.ItemEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemEventArgs gaugeItemEventArgs = new GaugeItemEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemStateChanged_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x001A4908 File Offset: 0x001A2B08
		private void <<EMPTY_NAME>>(object A_0, ItemMouseEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemMouseEventArgs gaugeItemMouseEventArgs = new GaugeItemMouseEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemMouseUp_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemMouseEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x001A4970 File Offset: 0x001A2B70
		private void <<EMPTY_NAME>>(object A_0, ItemMouseEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemMouseEventArgs gaugeItemMouseEventArgs = new GaugeItemMouseEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemMouseDown_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemMouseEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x001A49D8 File Offset: 0x001A2BD8
		private void <<EMPTY_NAME>>(object A_0, C1.Win.C1Gauge.ItemEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemEventArgs gaugeItemEventArgs = new GaugeItemEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemMouseEnter_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x001A4A40 File Offset: 0x001A2C40
		private void <<EMPTY_NAME>>(object A_0, C1.Win.C1Gauge.ItemEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemEventArgs gaugeItemEventArgs = new GaugeItemEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemMouseLeave_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x001A4AA8 File Offset: 0x001A2CA8
		private void <<EMPTY_NAME>>(object A_0, ItemMouseEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugeItemMouseEventArgs gaugeItemMouseEventArgs = new GaugeItemMouseEventArgs(oO0O, this, A_1);
			string a_ = "GaugeItemMouseMove_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeItemMouseEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x001A4B10 File Offset: 0x001A2D10
		private void <<EMPTY_NAME>>(object A_0, PointerValueChangedEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Pointer.Owner.Owner;
			GaugePointerValueChangedEventArgs gaugePointerValueChangedEventArgs = new GaugePointerValueChangedEventArgs(oO0O, this, A_1.Pointer.Owner, oO0O, A_1.Pointer);
			string a_ = "GaugePointerValueChanged_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugePointerValueChangedEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x001A4B94 File Offset: 0x001A2D94
		private void <<EMPTY_NAME>>(object A_0, PointerDragEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugePointerDragEventArgs gaugePointerDragEventArgs = new GaugePointerDragEventArgs(oO0O, this, A_1);
			string a_ = "PointerDragMove_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugePointerDragEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x001A4BFC File Offset: 0x001A2DFC
		private void <<EMPTY_NAME>>(object A_0, PointerDragEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugePointerDragEventArgs gaugePointerDragEventArgs = new GaugePointerDragEventArgs(oO0O, this, A_1);
			string a_ = "PointerDragBegin_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugePointerDragEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x001A4C64 File Offset: 0x001A2E64
		private void <<EMPTY_NAME>>(object A_0, FormatLabelEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Decorator.Owner.Owner;
			GaugeFormatLabelEventArgs gaugeFormatLabelEventArgs = new GaugeFormatLabelEventArgs(oO0O, this, A_1);
			string a_ = "GaugeFormatLabel_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugeFormatLabelEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x001A4CD8 File Offset: 0x001A2ED8
		private void <<EMPTY_NAME>>(object A_0, PointerDragEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugePointerDragEventArgs gaugePointerDragEventArgs = new GaugePointerDragEventArgs(oO0O, this, A_1);
			string a_ = "PointerDragEnd_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugePointerDragEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x001A4D40 File Offset: 0x001A2F40
		private void <<EMPTY_NAME>>(object A_0, PointerDragEventArgs A_1)
		{
			oO0O oO0O = (oO0O)A_1.Container;
			GaugePointerDragEventArgs gaugePointerDragEventArgs = new GaugePointerDragEventArgs(oO0O, this, A_1);
			string a_ = "PointerDragCancel_" + Conversions.ToString(oO0O.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				gaugePointerDragEventArgs
			}, false, this.mmname + "," + oO0O.Name, false);
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x001A4DA8 File Offset: 0x001A2FA8
		private void <<EMPTY_NAME>>(object A_0, CancelTaskArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTaskEventArgs ganttTaskEventArgs = new GanttTaskEventArgs(ganttView, this, A_1);
			string a_ = "AfterEditTask_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTaskEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x001A4E0C File Offset: 0x001A300C
		private void <<EMPTY_NAME>>(object A_0, CancelTaskArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTaskEventArgs ganttTaskEventArgs = new GanttTaskEventArgs(ganttView, this, A_1);
			string a_ = "BeforeEditTask_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTaskEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x001A4E70 File Offset: 0x001A3070
		private void <<EMPTY_NAME>>(object A_0, CancelTaskArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTaskEventArgs ganttTaskEventArgs = new GanttTaskEventArgs(ganttView, this, A_1);
			string a_ = "BeforeAddTask_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTaskEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x001A4ED4 File Offset: 0x001A30D4
		private void <<EMPTY_NAME>>(object A_0, CancelTaskArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTaskEventArgs ganttTaskEventArgs = new GanttTaskEventArgs(ganttView, this, A_1);
			string a_ = "BeforeRemoveTask_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTaskEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x001A4F38 File Offset: 0x001A3138
		private void <<EMPTY_NAME>>(object A_0, CancelTasksArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTasksEventArgs ganttTasksEventArgs = new GanttTasksEventArgs(ganttView, this, A_1);
			string a_ = "BeforeMoveTasks_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTasksEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x001A4F9C File Offset: 0x001A319C
		private void <<EMPTY_NAME>>(object A_0, TaskBarTooltipEventArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttTaskBarTooltipEventArgs ganttTaskBarTooltipEventArgs = new GanttTaskBarTooltipEventArgs(ganttView, this, A_1);
			string a_ = "TaskBarTooltip_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttTaskBarTooltipEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x001A5000 File Offset: 0x001A3200
		private void <<EMPTY_NAME>>(object A_0, TaskBarClickEventArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			if ((DateTime.Now - ganttView.O._0O_oOo0_o_O.).TotalSeconds <= 0.6)
			{
				GanttTaskBarClickEventArgs ganttTaskBarClickEventArgs = new GanttTaskBarClickEventArgs(ganttView, this, A_1);
				string a_ = "TaskBarClick_" + Conversions.ToString(ganttView.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					ganttTaskBarClickEventArgs
				}, false, this.mmname + "," + ganttView.Name, false);
			}
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x001A5088 File Offset: 0x001A3288
		private void <<EMPTY_NAME>>(object A_0, PaintDayEventArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			GanttPaintDayEventArgs ganttPaintDayEventArgs = new GanttPaintDayEventArgs(ganttView, this, A_1);
			string a_ = "PaintDay_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				ganttPaintDayEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x001A50EC File Offset: 0x001A32EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			GanttView ganttView = (GanttView)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(ganttView, this);
			string a_ = "SelectedIndexChanged_" + Conversions.ToString(ganttView.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + ganttView.Name, false);
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x001A5150 File Offset: 0x001A3350
		private void <<EMPTY_NAME>>(object A_0, ToolStripItemClickedEventArgs A_1)
		{
			if (!A_1.ClickedItem.Name.StartsWith("ts"))
			{
				Control parent = this.O_.0OO_.(A_1.ClickedItem).Parent;
				GannttStripItemClikEventArgs gannttStripItemClikEventArgs = new GannttStripItemClikEventArgs(parent, this, A_1);
				string a_ = "GannttStripItemClik_" + Conversions.ToString(parent.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					gannttStripItemClikEventArgs
				}, false, this.mmname + "," + parent.Name, false);
			}
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x001A51D4 File Offset: 0x001A33D4
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2InitializationCompletedEventArgs A_1)
		{
			WebViewer webViewer = (WebViewer)A_0;
			if (webViewer.CoreWebView2 != null)
			{
				webViewer.CoreWebView2.Settings.AreDevToolsEnabled = webViewer.AreDevToolsEnabled;
				webViewer.CoreWebView2.Settings.AreDefaultContextMenusEnabled = webViewer.AreDefaultContextMenusEnabled;
				webViewer.CoreWebView2.Settings.AreBrowserAcceleratorKeysEnabled = webViewer.AreBrowserAcceleratorKeysEnabled;
				webViewer.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
				webViewer.CoreWebView2.Settings.AreHostObjectsAllowed = true;
				webViewer.CoreWebView2.Settings.IsWebMessageEnabled = true;
				webViewer.CoreWebView2.NavigationStarting += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.NavigationCompleted += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.ContentLoading += this.O0_0__0o._00o.;
				webViewer.CoreWebView2.SourceChanged += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.DOMContentLoaded += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.ScriptDialogOpening += this.OO0._oooOO.;
				webViewer.CoreWebView2.StatusBarTextChanged += this.O.oO0O_.;
				webViewer.CoreWebView2.ContextMenuRequested += this.O0_0__0o._00o.;
				webViewer.CoreWebView2.HistoryChanged += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.WebMessageReceived += this.OO0._oooOO.;
				webViewer.CoreWebView2.NewWindowRequested += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.WebResourceRequested += this.OO0._oooOO.;
				webViewer.CoreWebView2.WebResourceResponseReceived += this.OO0._oooOO.;
				webViewer.CoreWebView2.SaveAsUIShowing += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.DownloadStarting += this.O0o.0Oo0_ooOo_.;
				webViewer.CoreWebView2.PermissionRequested += this.O0o.0Oo0_ooOo_.;
			}
			InitializationCompletedEventArgs initializationCompletedEventArgs = new InitializationCompletedEventArgs(webViewer, this, A_1);
			string a_ = "InitializationCompleted_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				initializationCompletedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x001A5428 File Offset: 0x001A3628
		private WebViewer <<EMPTY_NAME>>(CoreWebView2 A_0)
		{
			try
			{
				foreach (Control control in this.Controls)
				{
					if (control.BaseControl is WebViewer && ((WebViewer)control.BaseControl).CoreWebView2 == A_0)
					{
						return (WebViewer)control.BaseControl;
					}
				}
			}
			finally
			{
				IEnumerator<Control> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			return null;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x001A54A0 File Offset: 0x001A36A0
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2NavigationStartingEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			NavigationStartingEventArgs navigationStartingEventArgs = new NavigationStartingEventArgs(webViewer, this, A_1);
			string a_2 = "NavigationStarting_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				navigationStartingEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x001A550C File Offset: 0x001A370C
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2NavigationCompletedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			NavigationCompletedEventArgs navigationCompletedEventArgs = new NavigationCompletedEventArgs(webViewer, this, A_1);
			string a_2 = "NavigationCompleted_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				navigationCompletedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x001A5578 File Offset: 0x001A3778
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2ContentLoadingEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			ContentLoadingEventArgs contentLoadingEventArgs = new ContentLoadingEventArgs(webViewer, this, A_1);
			string a_2 = "ContentLoading_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				contentLoadingEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x001A55E4 File Offset: 0x001A37E4
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2SourceChangedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			SourceChangedEventArgs sourceChangedEventArgs = new SourceChangedEventArgs(webViewer, this, A_1);
			string a_2 = "SourceChanged_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				sourceChangedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x001A5650 File Offset: 0x001A3850
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2DOMContentLoadedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			DOMContentLoadedEventArgs domcontentLoadedEventArgs = new DOMContentLoadedEventArgs(webViewer, this, A_1);
			string a_2 = "DOMContentLoaded_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				domcontentLoadedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x001A56BC File Offset: 0x001A38BC
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2ScriptDialogOpeningEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			ScriptDialogOpeningEventArgs scriptDialogOpeningEventArgs = new ScriptDialogOpeningEventArgs(webViewer, this, A_1);
			string a_2 = "ScriptDialogOpening_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				scriptDialogOpeningEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x001A5728 File Offset: 0x001A3928
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2ContextMenuRequestedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			ContextMenuRequestedEventArgs contextMenuRequestedEventArgs = new ContextMenuRequestedEventArgs(webViewer, this, A_1);
			string a_2 = "ContextMenuRequested_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				contextMenuRequestedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x001A5794 File Offset: 0x001A3994
		private void <<EMPTY_NAME>>(object A_0, object A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			ControlEventArgs controlEventArgs = new ControlEventArgs(webViewer, this);
			string a_2 = "StatusBarTextChanged_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x001A5800 File Offset: 0x001A3A00
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2DownloadStartingEventArgs A_1)
		{
			Form.c c = new Form.c();
			c.a = this;
			CoreWebView2 a_ = (CoreWebView2)A_0;
			c.a = this.O0___OOO._.(a_);
			DownloadStartingEventArgs downloadStartingEventArgs = new DownloadStartingEventArgs(c.a, this, A_1);
			c.a = "DownloadStarting_" + Conversions.ToString(c.a.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., c.a, new object[]
			{
				downloadStartingEventArgs
			}, false, this.mmname + "," + c.a.Name, false);
			c.a = A_1.DownloadOperation;
			if (c.a.O_0._O. != null)
			{
				c.a.O_0._O.[c.a] = new TaskCompletionSource<int>();
				c.a.O_0._O..SetResult(c.a);
			}
			if (!A_1.Cancel)
			{
				Form.e e = new Form.e();
				e.a = c;
				e.a = DateTime.MinValue;
				e.a = new EventHandler<object>(e.a);
				e.b = new EventHandler<object>(e.b);
				e.a.a.O_oOO._o0o0..TryAdd(e.a.a, e.a);
				e.a.a.O_0._O..TryAdd(e.a.a, e.b);
				e.a.a.BytesReceivedChanged += e.a;
				e.a.a.StateChanged += e.b;
			}
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x001A59A0 File Offset: 0x001A3BA0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			WebViewer webViewer = (WebViewer)A_0;
			ControlEventArgs controlEventArgs = new ControlEventArgs(webViewer, this);
			string a_ = "ZoomFactorChanged_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x001A5A04 File Offset: 0x001A3C04
		private void <<EMPTY_NAME>>(object A_0, object A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			ControlEventArgs controlEventArgs = new ControlEventArgs(webViewer, this);
			string a_2 = "HistoryChanged_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				controlEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x001A5A70 File Offset: 0x001A3C70
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2WebMessageReceivedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			WebMessageReceivedEventArgs webMessageReceivedEventArgs = new WebMessageReceivedEventArgs(webViewer, this, A_1);
			string a_2 = "WebMessageReceived_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				webMessageReceivedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x001A5ADC File Offset: 0x001A3CDC
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2NewWindowRequestedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			NewWindowRequestedEventArgs newWindowRequestedEventArgs = new NewWindowRequestedEventArgs(webViewer, this, A_1);
			string a_2 = "NewWindowRequested_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				newWindowRequestedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x001A5B48 File Offset: 0x001A3D48
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2WebResourceRequestedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			WebResourceRequestedEventArgs webResourceRequestedEventArgs = new WebResourceRequestedEventArgs(webViewer, this, A_1);
			string a_2 = "WebResourceRequested_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				webResourceRequestedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x001A5BB4 File Offset: 0x001A3DB4
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2WebResourceResponseReceivedEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			WebViewer webViewer = this.O0___OOO._.(a_);
			WebResourceResponseReceivedEventArgs webResourceResponseReceivedEventArgs = new WebResourceResponseReceivedEventArgs(webViewer, this, A_1);
			string a_2 = "WebResourceResponseReceived_" + Conversions.ToString(webViewer.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
			{
				webResourceResponseReceivedEventArgs
			}, false, this.mmname + "," + webViewer.Name, false);
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x001A5C20 File Offset: 0x001A3E20
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2SaveAsUIShowingEventArgs A_1)
		{
			CoreWebView2 a_ = (CoreWebView2)A_0;
			if (!this.O0___OOO._.(a_).AreSaveAsEnabled)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x001A5C49 File Offset: 0x001A3E49
		private void <<EMPTY_NAME>>(object A_0, CoreWebView2PermissionRequestedEventArgs A_1)
		{
			if (A_1.PermissionKind == CoreWebView2PermissionKind.MultipleAutomaticDownloads)
			{
				A_1.State = CoreWebView2PermissionState.Allow;
				A_1.SavesInProfile = true;
				A_1.Handled = true;
			}
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x001A5C69 File Offset: 0x001A3E69
		private void <<EMPTY_NAME>>(object A_0, DrawListViewColumnHeaderEventArgs A_1)
		{
			A_1.DrawDefault = true;
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x001A5C72 File Offset: 0x001A3E72
		private void <<EMPTY_NAME>>(object A_0, DrawListViewItemEventArgs A_1)
		{
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x001A5C74 File Offset: 0x001A3E74
		private void <<EMPTY_NAME>>(object A_0, CacheVirtualItemsEventArgs A_1)
		{
			O0o__o_0O_ a_ = (O0o__o_0O_)A_0;
			int startIndex = A_1.StartIndex;
			int endIndex = A_1.EndIndex;
			for (int i = startIndex; i <= endIndex; i++)
			{
				this.O0O_._o___OO__.(a_, i);
			}
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x001A5CA8 File Offset: 0x001A3EA8
		private void <<EMPTY_NAME>>(O0o__o_0O_ A_0, int A_1)
		{
			if (!A_0.OO.0O..ContainsKey(A_1))
			{
				o0o o0o = new o0o();
				o0o.o0o.oOOoOO0.(A_0.OO.0O.());
				if (A_0.Columns.Count > 0)
				{
					int num = A_0.Columns.Count - 1;
					for (int i = 1; i <= num; i++)
					{
						o0o.SubItems.Add("").Name = A_0.Columns[i].Name;
					}
				}
				ListViewRowEventArgs listViewRowEventArgs = new ListViewRowEventArgs(A_0, this, new ListViewRow(o0o), A_1);
				string a_ = "RetrieveVirtualRow_" + Conversions.ToString(A_0.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					listViewRowEventArgs
				}, false, this.mmname + "," + A_0.Name, false);
				if (Operators.CompareString(o0o.ImageKey, "", true) > 0)
				{
					int num2 = A_0.SmallImageList.Images.IndexOfKey(o0o.ImageKey);
					if (num2 >= 0)
					{
						o0o.ImageIndex = num2;
					}
					else
					{
						num2 = A_0.LargeImageList.Images.IndexOfKey(o0o.ImageKey);
						if (num2 >= 0)
						{
							o0o.ImageIndex = num2;
						}
					}
				}
				if (A_0.CheckBoxes && !o0o.Checked)
				{
					o0o.Checked = true;
					o0o.Checked = false;
				}
				A_0.OO.0O..Add(A_1, new ListViewRow(o0o));
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06003C7E RID: 15486 RVA: 0x001A5E0F File Offset: 0x001A400F
		public FormPanel Panel
		{
			get
			{
				return this.Pane;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06003C7F RID: 15487 RVA: 0x001A5E18 File Offset: 0x001A4018
		public Form BaseForm
		{
			get
			{
				Form result;
				if (this.Pane != null && this.Pane.FindForm() != Main.O0.oOO00.)
				{
					result = this.Pane.FindForm();
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06003C80 RID: 15488 RVA: 0x001A5E50 File Offset: 0x001A4050
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoOpen
		{
			get
			{
				return Convert.ToBoolean(RuntimeHelpers.GetObjectValue(this.oOOo0OOO_o_.O0.["AutoOpen"]));
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06003C81 RID: 15489 RVA: 0x001A5E6C File Offset: 0x001A406C
		public string TableName
		{
			get
			{
				return this.oOOo0OOO_o_.O0.["Table"].ToString();
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06003C82 RID: 15490 RVA: 0x001A5E83 File Offset: 0x001A4083
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Category
		{
			get
			{
				return this.oOOo0OOO_o_.O0.["pth"].ToString();
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06003C83 RID: 15491 RVA: 0x001A5E9A File Offset: 0x001A409A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool IsMain
		{
			get
			{
				return this.FormStyle == FormStyleEnum.主窗口;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06003C84 RID: 15492 RVA: 0x001A5EA5 File Offset: 0x001A40A5
		[o_00__("0705")]
		public bool Opened
		{
			get
			{
				return this.Pane != null && this.Pane.FindForm() != null;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06003C85 RID: 15493 RVA: 0x001A5EBF File Offset: 0x001A40BF
		// (set) Token: 0x06003C86 RID: 15494 RVA: 0x001A5EC7 File Offset: 0x001A40C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FormStyleEnum FormStyle
		{
			get
			{
				return this.oo_.Ooo0.;
			}
			set
			{
				this.oo_.Ooo0. = value;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06003C87 RID: 15495 RVA: 0x001A5ED0 File Offset: 0x001A40D0
		// (set) Token: 0x06003C88 RID: 15496 RVA: 0x001A5ED8 File Offset: 0x001A40D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShowIcon
		{
			get
			{
				return this.OOoo0O_0.__0.;
			}
			set
			{
				this.OOoo0O_0.__0. = value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x06003C89 RID: 15497 RVA: 0x001A5EE1 File Offset: 0x001A40E1
		// (set) Token: 0x06003C8A RID: 15498 RVA: 0x001A5EE9 File Offset: 0x001A40E9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ControlBox
		{
			get
			{
				return this.OO0_.Oo0oo.;
			}
			set
			{
				this.OO0_.Oo0oo. = value;
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x06003C8B RID: 15499 RVA: 0x001A5EF2 File Offset: 0x001A40F2
		// (set) Token: 0x06003C8C RID: 15500 RVA: 0x001A5EFA File Offset: 0x001A40FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MaximizeBox
		{
			get
			{
				return this.oo00_0._O0_.;
			}
			set
			{
				this.oo00_0._O0_. = value;
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06003C8D RID: 15501 RVA: 0x001A5F03 File Offset: 0x001A4103
		// (set) Token: 0x06003C8E RID: 15502 RVA: 0x001A5F0B File Offset: 0x001A410B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MinimizeBox
		{
			get
			{
				return this.o00o_.O0.;
			}
			set
			{
				this.o00o_.O0. = value;
			}
		}

		// Token: 0x17000D2F RID: 3375
		// (get) Token: 0x06003C8F RID: 15503 RVA: 0x001A5F14 File Offset: 0x001A4114
		// (set) Token: 0x06003C90 RID: 15504 RVA: 0x001A5F1C File Offset: 0x001A411C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool DockTitle
		{
			get
			{
				return this.OO0o_o0._OOO_0.;
			}
			set
			{
				this.OO0o_o0._OOO_0. = value;
			}
		}

		// Token: 0x17000D30 RID: 3376
		// (get) Token: 0x06003C91 RID: 15505 RVA: 0x001A5F25 File Offset: 0x001A4125
		// (set) Token: 0x06003C92 RID: 15506 RVA: 0x001A5F30 File Offset: 0x001A4130
		public string Text
		{
			get
			{
				return this.o_oOOo0.O.;
			}
			set
			{
				this.o_oOOo0.O. = value;
				if (this.Pane != null && this.Pane.FindForm() != null)
				{
					if (this.Pane.FindForm() != Main.O0.oOO00.)
					{
						this.Pane.FindForm().Text = value;
						return;
					}
					if (this.Pane.Parent != null)
					{
						this.Pane.Parent.Text = value;
					}
				}
			}
		}

		// Token: 0x17000D31 RID: 3377
		// (get) Token: 0x06003C93 RID: 15507 RVA: 0x001A5F9B File Offset: 0x001A419B
		// (set) Token: 0x06003C94 RID: 15508 RVA: 0x001A5FA3 File Offset: 0x001A41A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TabAlignment TabAlignment
		{
			get
			{
				return this.o_oOOo0.O.;
			}
			set
			{
				this.o_oOOo0.O. = value;
			}
		}

		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06003C95 RID: 15509 RVA: 0x001A5FAC File Offset: 0x001A41AC
		// (set) Token: 0x06003C96 RID: 15510 RVA: 0x001A5FB4 File Offset: 0x001A41B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string ImageFile
		{
			get
			{
				return this.OOo.0_O0O00_.;
			}
			set
			{
				this.OOo.0_O0O00_. = value;
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06003C97 RID: 15511 RVA: 0x001A5FBD File Offset: 0x001A41BD
		// (set) Token: 0x06003C98 RID: 15512 RVA: 0x001A5FCA File Offset: 0x001A41CA
		public Color BackColor
		{
			get
			{
				return this.Pane.BackColor;
			}
			set
			{
				this.Pane.BackColor = value;
			}
		}

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x06003C99 RID: 15513 RVA: 0x001A5FD8 File Offset: 0x001A41D8
		// (set) Token: 0x06003C9A RID: 15514 RVA: 0x001A5FDB File Offset: 0x001A41DB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string BackGroundImageFile
		{
			get
			{
				return null;
			}
			set
			{
				this.Pane.BackgroundImage = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x06003C9B RID: 15515 RVA: 0x001A5FEE File Offset: 0x001A41EE
		// (set) Token: 0x06003C9C RID: 15516 RVA: 0x001A5FFB File Offset: 0x001A41FB
		public Image Image
		{
			get
			{
				return this.Pane.BackgroundImage;
			}
			set
			{
				this.Pane.BackgroundImage = value;
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x06003C9D RID: 15517 RVA: 0x001A6009 File Offset: 0x001A4209
		// (set) Token: 0x06003C9E RID: 15518 RVA: 0x001A6016 File Offset: 0x001A4216
		[EditorBrowsable(EditorBrowsableState.Never)]
		public ImageLayout BackgroundImageLayout
		{
			get
			{
				return this.Pane.BackgroundImageLayout;
			}
			set
			{
				this.Pane.BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x06003C9F RID: 15519 RVA: 0x001A6024 File Offset: 0x001A4224
		// (set) Token: 0x06003CA0 RID: 15520 RVA: 0x001A6031 File Offset: 0x001A4231
		public ImageLayout ImageLayout
		{
			get
			{
				return this.Pane.BackgroundImageLayout;
			}
			set
			{
				this.Pane.BackgroundImageLayout = value;
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x001A603F File Offset: 0x001A423F
		// (set) Token: 0x06003CA2 RID: 15522 RVA: 0x001A6047 File Offset: 0x001A4247
		[EditorBrowsable(EditorBrowsableState.Never)]
		public FormStartPosition StartPosition
		{
			get
			{
				return this.o_oOOo0.O.;
			}
			set
			{
				this.o_oOOo0.O. = value;
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06003CA3 RID: 15523 RVA: 0x001A6050 File Offset: 0x001A4250
		// (set) Token: 0x06003CA4 RID: 15524 RVA: 0x001A6058 File Offset: 0x001A4258
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool TopMost
		{
			get
			{
				return this.O._o0000.;
			}
			set
			{
				this.O._o0000. = value;
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06003CA5 RID: 15525 RVA: 0x001A6061 File Offset: 0x001A4261
		// (set) Token: 0x06003CA6 RID: 15526 RVA: 0x001A6069 File Offset: 0x001A4269
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Left
		{
			get
			{
				return this.oo_.Ooo0.;
			}
			set
			{
				this.oo_.Ooo0. = value;
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x001A6072 File Offset: 0x001A4272
		// (set) Token: 0x06003CA8 RID: 15528 RVA: 0x001A607A File Offset: 0x001A427A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Top
		{
			get
			{
				return this.oo__o_00.__.;
			}
			set
			{
				this.oo__o_00.__. = value;
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06003CA9 RID: 15529 RVA: 0x001A6083 File Offset: 0x001A4283
		// (set) Token: 0x06003CAA RID: 15530 RVA: 0x001A6090 File Offset: 0x001A4290
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Width
		{
			get
			{
				return this.Pane.Width;
			}
			set
			{
				this.Pane.Width = value;
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06003CAB RID: 15531 RVA: 0x001A609E File Offset: 0x001A429E
		// (set) Token: 0x06003CAC RID: 15532 RVA: 0x001A60AB File Offset: 0x001A42AB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int Height
		{
			get
			{
				return this.Pane.Height;
			}
			set
			{
				this.Pane.Height = value;
			}
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x001A60B9 File Offset: 0x001A42B9
		[o_00__("2312")]
		public void SetBounds(int x, int y, int Width, int Height)
		{
			if (this.Pane.FindForm() != Main.O0.oOO00.)
			{
				Form form = this.Pane.FindForm();
				form.ClientSize = new Size(Width, Height);
				form.Location = new Point(x, y);
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06003CAE RID: 15534 RVA: 0x001A60F4 File Offset: 0x001A42F4
		// (set) Token: 0x06003CAF RID: 15535 RVA: 0x001A60FC File Offset: 0x001A42FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DockAreaEnum DockArea
		{
			get
			{
				return this.oo_.Ooo0.;
			}
			set
			{
				this.oo_.Ooo0. = value;
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06003CB0 RID: 15536 RVA: 0x001A6105 File Offset: 0x001A4305
		// (set) Token: 0x06003CB1 RID: 15537 RVA: 0x001A610D File Offset: 0x001A430D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AllowResize
		{
			get
			{
				return this.oOo.___0.;
			}
			set
			{
				this.oOo.___0. = value;
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06003CB2 RID: 15538 RVA: 0x001A6116 File Offset: 0x001A4316
		// (set) Token: 0x06003CB3 RID: 15539 RVA: 0x001A611E File Offset: 0x001A431E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoLayout
		{
			get
			{
				return this.oOo_.oooOO0.;
			}
			set
			{
				this.oOo_.oooOO0. = value;
			}
		}

		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x06003CB4 RID: 15540 RVA: 0x001A6127 File Offset: 0x001A4327
		// (set) Token: 0x06003CB5 RID: 15541 RVA: 0x001A612F File Offset: 0x001A432F
		public bool AutoResizeFonts
		{
			get
			{
				return this.o0O_0O0._o.;
			}
			set
			{
				this.o0O_0O0._o. = value;
			}
		}

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x06003CB6 RID: 15542 RVA: 0x001A6138 File Offset: 0x001A4338
		// (set) Token: 0x06003CB7 RID: 15543 RVA: 0x001A6140 File Offset: 0x001A4340
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShowDockCaption
		{
			get
			{
				return this.oO.0o_O__0.;
			}
			set
			{
				this.oO.0o_O__0. = value;
			}
		}

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x06003CB8 RID: 15544 RVA: 0x001A6149 File Offset: 0x001A4349
		// (set) Token: 0x06003CB9 RID: 15545 RVA: 0x001A6151 File Offset: 0x001A4351
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShowCloseButton
		{
			get
			{
				return this.o0o0.oo_0o.;
			}
			set
			{
				this.o0o0.oo_0o. = value;
			}
		}

		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06003CBA RID: 15546 RVA: 0x001A615A File Offset: 0x001A435A
		// (set) Token: 0x06003CBB RID: 15547 RVA: 0x001A6162 File Offset: 0x001A4362
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool AutoHide
		{
			get
			{
				return this.o_00.0OO.;
			}
			set
			{
				this.o_00.0OO. = value;
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x001A616C File Offset: 0x001A436C
		// (set) Token: 0x06003CBD RID: 15549 RVA: 0x001A6194 File Offset: 0x001A4394
		public bool TimerEnabled
		{
			get
			{
				return this.Timer != null && this.Timer.Enabled;
			}
			set
			{
				if (value && this.Timer == null)
				{
					this.Timer = new System.Windows.Forms.Timer();
					if (this.TimerInterval > 0)
					{
						this.Timer.Interval = this.TimerInterval;
					}
					else
					{
						this.Timer.Interval = 1000;
					}
				}
				if (this.Timer != null)
				{
					this.Timer.Enabled = value;
				}
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x001A61F7 File Offset: 0x001A43F7
		// (set) Token: 0x06003CBF RID: 15551 RVA: 0x001A61FF File Offset: 0x001A43FF
		public int TimerInterval
		{
			get
			{
				return this.o.o_oo0.;
			}
			set
			{
				if (this.Timer != null)
				{
					this.Timer.Interval = value;
				}
				this.o.o_oo0. = value;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x001A621C File Offset: 0x001A441C
		// (set) Token: 0x06003CC1 RID: 15553 RVA: 0x001A6229 File Offset: 0x001A4429
		public bool AutoScroll
		{
			get
			{
				return this.Pane.AutoScroll;
			}
			set
			{
				this.Pane.AutoScroll = value;
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x001A6237 File Offset: 0x001A4437
		// (set) Token: 0x06003CC3 RID: 15555 RVA: 0x001A6244 File Offset: 0x001A4444
		[o_00__("1853")]
		public Size ExtendSize
		{
			get
			{
				return this.Pane.AutoScrollMinSize;
			}
			set
			{
				this.Pane.AutoScrollMinSize = value;
			}
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x001A6252 File Offset: 0x001A4452
		[o_00__("1574")]
		public void StopRedraw()
		{
			ShareLibriay.LockWindowUpdate(this.Pane.Handle);
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x001A6265 File Offset: 0x001A4465
		[o_00__("1574")]
		public void ResumeRedraw()
		{
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x001A6272 File Offset: 0x001A4472
		public void Refresh()
		{
			this.Pane.Refresh();
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003CC7 RID: 15559 RVA: 0x001A627F File Offset: 0x001A447F
		// (set) Token: 0x06003CC8 RID: 15560 RVA: 0x001A6290 File Offset: 0x001A4490
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string PageSetting
		{
			get
			{
				return O__OO0__O.O.__.(this.O_0_.o_0OO_oO., false, '\t', false);
			}
			set
			{
				this.O.O0_o__0OOOoo. = value;
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003CC9 RID: 15561 RVA: 0x001A6299 File Offset: 0x001A4499
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PrintPageProperty Page
		{
			get
			{
				if (Operators.CompareString(this.O.O0_o__0OOOoo., "", true) > 0)
				{
					O__OO0__O.oO_OO0.OOoOO.(this.O_0_.o_0OO_oO., this.O.O0_o__0OOOoo., '\t');
					this.O.O0_o__0OOOoo. = "";
				}
				return this.O_0_.o_0OO_oO.;
			}
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x001A62D3 File Offset: 0x001A44D3
		[o_00__("1590")]
		public PrintDoc GernatePrintDoc()
		{
			return this.GernatePrintDoc(this.Pane);
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x001A62E4 File Offset: 0x001A44E4
		[o_00__("2437")]
		public PrintDoc GernatePrintDoc(object Control)
		{
			PrintDoc result;
			if (Control is GroupBox)
			{
				result = this.GernatePrintDoc(((GroupBox)Control).BaseControl);
			}
			else if (Control is Panel)
			{
				result = this.GernatePrintDoc(((Panel)Control).BaseControl);
			}
			else if (Control is TabPage)
			{
				result = this.GernatePrintDoc((TabPage)Control);
			}
			else if (Control is SplitPanel)
			{
				result = this.GernatePrintDoc(((SplitPanel)Control).BaseControl);
			}
			else if (Control is NavPage)
			{
				result = this.GernatePrintDoc((NavPage)Control);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003CCC RID: 15564 RVA: 0x001A6376 File Offset: 0x001A4576
		// (set) Token: 0x06003CCD RID: 15565 RVA: 0x001A637E File Offset: 0x001A457E
		public bool PrintAutoMoveByLine { get; set; }

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003CCE RID: 15566 RVA: 0x001A6387 File Offset: 0x001A4587
		// (set) Token: 0x06003CCF RID: 15567 RVA: 0x001A638F File Offset: 0x001A458F
		public bool PrintAutoMoveByTable { get; set; }

		// Token: 0x06003CD0 RID: 15568 RVA: 0x001A6398 File Offset: 0x001A4598
		[EditorBrowsable(EditorBrowsableState.Never)]
		public PrintDoc GernatePrintDoc(Control Container)
		{
			int num;
			PrintDoc result;
			int num19;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				PrintDoc printDoc = new PrintDoc();
				IL_10:
				num2 = 3;
				DataTable dataTable = new DataTable();
				IL_19:
				num2 = 4;
				this.O_oO_0o_.oo. = 0;
				IL_22:
				num2 = 5;
				printDoc.ResolvedUnit = UnitTypeEnum.Mm;
				IL_2C:
				num2 = 6;
				dataTable.Columns.Add("Name", typeof(string));
				IL_4A:
				num2 = 7;
				dataTable.Columns.Add("Control", typeof(Control));
				IL_68:
				num2 = 8;
				dataTable.Columns.Add("Left", typeof(double));
				IL_86:
				num2 = 9;
				dataTable.Columns.Add("Top", typeof(double));
				IL_A5:
				num2 = 10;
				dataTable.Columns.Add("Width", typeof(double));
				IL_C4:
				num2 = 11;
				dataTable.Columns.Add("Height", typeof(double));
				IL_E3:
				num2 = 12;
				dataTable.Columns.Add("Right", typeof(double));
				IL_102:
				num2 = 13;
				dataTable.Columns.Add("Bottom", typeof(double));
				IL_121:
				num2 = 14;
				dataTable.Columns.Add("MinRows", typeof(int));
				IL_140:
				num2 = 15;
				dataTable.Columns.Add("MaxRows", typeof(int));
				IL_15F:
				num2 = 16;
				dataTable.Columns.Add("NewPage", typeof(bool));
				IL_17E:
				num2 = 17;
				dataTable.Columns.Add("PrintRowNumber", typeof(int));
				IL_19D:
				num2 = 18;
				dataTable.Columns.Add("PrintBorder", typeof(bool));
				IL_1BC:
				num2 = 19;
				dataTable.Columns.Add("Index", typeof(double));
				IL_1DB:
				num2 = 20;
				printDoc.PrinterName = this.Page.PrinterName;
				IL_1F0:
				num2 = 21;
				C1PageSettings c1PageSettings = printDoc.PageSetting;
				IL_1FC:
				num2 = 22;
				c1PageSettings.PaperKind = this.Page.PaperKind;
				IL_211:
				num2 = 23;
				if (!this.Page.Landscape)
				{
					goto IL_22C;
				}
				IL_221:
				num2 = 24;
				c1PageSettings.Landscape = true;
				IL_22C:
				num2 = 25;
				if (this.Page.Width <= 0.0 || this.Page.Height <= 0.0)
				{
					goto IL_28F;
				}
				IL_25B:
				num2 = 26;
				c1PageSettings.Width = this.Page.Width;
				IL_275:
				num2 = 27;
				c1PageSettings.Height = this.Page.Height;
				IL_28F:
				num2 = 28;
				c1PageSettings.LeftMargin = this.Page.LeftMargin;
				IL_2A9:
				num2 = 29;
				c1PageSettings.RightMargin = this.Page.RightMargin;
				IL_2C3:
				num2 = 30;
				c1PageSettings.TopMargin = this.Page.TopMargin;
				IL_2DD:
				num2 = 31;
				c1PageSettings.BottomMargin = this.Page.BottomMargin;
				IL_2F7:
				c1PageSettings = null;
				IL_2FA:
				num2 = 33;
				IEnumerator enumerator = Container.Controls.GetEnumerator();
				int num4;
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_31D:
					num2 = 34;
					if (this.PrintSettings.CanExtend(control))
					{
						IL_332:
						num2 = 35;
						if (this.PrintSettings.GetPrintable(control))
						{
							IL_347:
							num2 = 37;
							DataRow dataRow = dataTable.NewRow();
							IL_353:
							num2 = 38;
							Control control2 = oooO0.O_0.Oo_00.(control);
							IL_35F:
							num2 = 39;
							control2.O0_.__0o. = this;
							IL_36A:
							num2 = 40;
							dataRow["Name"] = control2.Name;
							IL_380:
							num2 = 41;
							dataRow["Control"] = control2;
							IL_391:
							num2 = 42;
							dataRow["Left"] = (double)((float)control.Left / SysInfo.ScreenDpiX) * 25.4 + this.Page.LeftMargin;
							IL_3CA:
							num2 = 43;
							dataRow["Top"] = (double)((float)control.Top / SysInfo.ScreenDpiY) * 25.4 + this.Page.TopMargin;
							IL_403:
							num2 = 44;
							dataRow["Width"] = (double)((float)control.Width / SysInfo.ScreenDpiX) * 25.4;
							IL_430:
							num2 = 45;
							dataRow["Height"] = (double)((float)control.Height / SysInfo.ScreenDpiY) * 25.4;
							IL_45D:
							num2 = 46;
							dataRow["Right"] = (double)((float)(control.Left + control.Width) / SysInfo.ScreenDpiX) * 25.4 + this.Page.LeftMargin;
							IL_49E:
							num2 = 47;
							dataRow["Bottom"] = (double)((float)(control.Top + control.Height) / SysInfo.ScreenDpiY) * 25.4 + this.Page.TopMargin;
							IL_4DF:
							num2 = 48;
							dataRow["MinRows"] = this.PrintSettings.GetMinRows(control);
							IL_500:
							num2 = 49;
							dataRow["NewPage"] = this.PrintSettings.GetNewPage(control);
							IL_521:
							num2 = 50;
							dataRow["PrintBorder"] = this.PrintSettings.O_o0_o.O_.(control);
							IL_542:
							num2 = 51;
							if (control2.O0.__O_ooo. == ControlTypeEnum.Table)
							{
								IL_553:
								num2 = 52;
								int num3 = ((C1FlexGrid)control).Rows.Count - ((C1FlexGrid)control).Rows.Fixed;
								IL_57B:
								num2 = 53;
								int maxRows = this.PrintSettings.GetMaxRows(control);
								IL_58D:
								num2 = 54;
								dataRow["MaxRows"] = maxRows;
								IL_5A3:
								num2 = 55;
								if (maxRows > 0)
								{
									IL_5AB:
									num2 = 56;
									num4 = (int)Math.Round(Math.Max((double)num4, Math.Ceiling((double)num3 / (double)maxRows)));
								}
							}
							IL_5CA:
							num2 = 57;
							dataRow["PrintRowNumber"] = this.PrintSettings.GetPrintRowNumber(control);
							IL_5EB:
							num2 = 58;
							dataTable.Rows.Add(dataRow);
						}
					}
					IL_5FC:
					num2 = 59;
				}
				IL_60B:
				num2 = 60;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_623:
				num2 = 61;
				DataRow[] array = dataTable.Select("", "Top,Left", DataViewRowState.CurrentRows);
				IL_63B:
				num2 = 62;
				int num5 = array.Length - 1;
				for (int i = 0; i <= num5; i++)
				{
					IL_64B:
					num2 = 63;
					array[i]["Index"] = i;
					IL_664:
					num2 = 64;
				}
				IL_673:
				num2 = 65;
				array = dataTable.Select("", "index", DataViewRowState.CurrentRows);
				IL_68B:
				num2 = 66;
				int num6 = array.Length - 1;
				for (int j = 0; j <= num6; j++)
				{
					IL_69E:
					num2 = 67;
					if ((array[j]["Control"] is Table && this.PrintAutoMoveByTable) || (array[j]["Control"] is Line && this.PrintAutoMoveByLine))
					{
						IL_6E3:
						num2 = 68;
						bool flag = Conversions.ToBoolean(array[j]["NewPage"]);
						IL_6FC:
						num2 = 69;
						DataRow[] array2 = dataTable.Select(string.Concat(new string[]
						{
							"[Top] >= ",
							array[j]["Top"].ToString(),
							" And [Top] <= ",
							array[j]["Bottom"].ToString(),
							" And [Name] <> '",
							array[j]["Name"].ToString(),
							"'"
						}), "Index");
						IL_77D:
						num2 = 70;
						if (array2.Length > 0)
						{
							IL_78A:
							num2 = 71;
							array[j]["NewPage"] = false;
							IL_7A2:
							num2 = 72;
							int num7 = array2.Length - 1;
							int k = 0;
							while (k <= num7)
							{
								IL_7B5:
								num2 = 73;
								if (!(array2[k]["Control"] is Line))
								{
									goto IL_7FE;
								}
								IL_7CE:
								num2 = 74;
								if (Conversions.ToDouble(array2[k]["Bottom"]) <= Conversions.ToDouble(array[j]["Bottom"]))
								{
									IL_7FB:
									num2 = 77;
									goto IL_7FE;
								}
								IL_868:
								num2 = 82;
								k++;
								continue;
								IL_7FE:
								num2 = 78;
								array2[k]["Index"] = Conversions.ToDouble(array[j]["Index"]) - 1.0 + (double)(k + 1) * 1E-06;
								IL_843:
								num2 = 79;
								if (flag)
								{
									IL_84A:
									num2 = 80;
									flag = false;
									IL_850:
									num2 = 81;
									array2[k]["NewPage"] = true;
									goto IL_868;
								}
								goto IL_868;
							}
						}
					}
					IL_87A:
					num2 = 83;
				}
				IL_88C:
				num2 = 84;
				dataTable.AcceptChanges();
				IL_896:
				num2 = 85;
				if (num4 != 0)
				{
					goto IL_8A3;
				}
				IL_89D:
				num2 = 86;
				num4 = 1;
				IL_8A3:
				num2 = 87;
				int num8 = num4;
				for (int l = 1; l <= num8; l++)
				{
					IL_8B2:
					num2 = 88;
					array = dataTable.Select("", "index", DataViewRowState.CurrentRows);
					IL_8CA:
					num2 = 89;
					int num9 = array.Length - 1;
					for (int m = 0; m <= num9; m++)
					{
						IL_8DD:
						num2 = 90;
						if (Conversions.ToBoolean(array[m]["NewPage"]))
						{
							IL_8F9:
							num2 = 91;
							double num10 = Conversions.ToDouble(array[m]["Top"]) - printDoc.PageSetting.TopMargin.Value;
							IL_928:
							num2 = 92;
							int num11 = m;
							int num12 = array.Length - 1;
							for (int n = num11; n <= num12; n++)
							{
								IL_939:
								num2 = 93;
								array[n]["Top"] = Conversions.ToDouble(array[n]["Top"]) - num10;
								IL_967:
								num2 = 94;
								array[n]["Bottom"] = Conversions.ToDouble(array[n]["Bottom"]) - num10;
								IL_995:
								num2 = 95;
							}
						}
						IL_9A4:
						num2 = 96;
						object obj2;
						if (m == 0 || Conversions.ToBoolean(array[m]["NewPage"]))
						{
							IL_9C1:
							num2 = 97;
							obj2 = Conversions.ToDouble(array[m]["Top"]);
						}
						else
						{
							IL_9E4:
							num2 = 99;
							double num13 = Conversions.ToDouble(array[m]["Top"]);
							IL_9FD:
							num2 = 100;
							double num14 = Conversions.ToDouble(array[m - 1]["Top"]);
							IL_A18:
							num2 = 101;
							double num15 = Conversions.ToDouble(array[m - 1]["Bottom"]);
							IL_A33:
							num2 = 102;
							if (array[m]["Control"] is Line)
							{
								IL_A4C:
								num2 = 103;
								obj2 = "Prev.Bottom + " + Conversions.ToString(num13 - num15);
							}
							else
							{
								IL_A67:
								num2 = 105;
								if (num13 < num15)
								{
									IL_A70:
									num2 = 106;
									obj2 = "Prev.Top + " + Conversions.ToString(num13 - num14);
								}
								else
								{
									IL_A8B:
									num2 = 108;
									obj2 = "Prev.Bottom + " + Conversions.ToString(num13 - num15);
								}
							}
						}
						IL_AA4:
						num2 = 109;
						if (Conversions.ToBoolean(array[m]["NewPage"]))
						{
							IL_ABD:
							num2 = 110;
							int num16 = this.O_oO_0o_.oo. - 1;
							for (int num17 = 0; num17 <= num16; num17++)
							{
								IL_ACF:
								num2 = 111;
								RenderEmpty renderEmpty = new RenderEmpty();
								IL_AD9:
								num2 = 112;
								renderEmpty.BreakAfter = BreakEnum.Page;
								IL_AE4:
								num2 = 113;
								printDoc.Body.Children.Add(renderEmpty);
								IL_AFB:
								num2 = 114;
							}
							IL_B0A:
							num2 = 115;
							this.O_oO_0o_.oo. = 0;
						}
						IL_B14:
						num2 = 116;
						this.Oo.__00.(printDoc, array[m], l, obj2.ToString(), Conversions.ToBoolean(array[m]["NewPage"]), Conversions.ToBoolean(array[m]["PrintBorder"]));
						IL_B55:
						num2 = 117;
					}
					IL_B67:
					num2 = 118;
					dataTable.RejectChanges();
					IL_B71:
					num2 = 119;
					if (l < num4)
					{
						IL_B7A:
						num2 = 120;
						RenderEmpty renderEmpty2 = new RenderEmpty();
						IL_B84:
						num2 = 121;
						renderEmpty2.BreakAfter = BreakEnum.Page;
						IL_B8F:
						num2 = 122;
						printDoc.Body.Children.Add(renderEmpty2);
					}
					IL_BA6:
					num2 = 123;
				}
				IL_BB8:
				num2 = 124;
				printDoc.AutoRotate = false;
				IL_BC3:
				num2 = 125;
				result = printDoc;
				IL_BC9:
				goto IL_E13;
				IL_BCE:
				int num18 = num19 + 1;
				num19 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num18);
				IL_DD4:
				goto IL_E08;
				IL_DD6:
				num19 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_DE6:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num19 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_DD6;
			}
			IL_E08:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_E13:
			if (num19 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x001A71E0 File Offset: 0x001A53E0
		private void <<EMPTY_NAME>>(C1PrintDocument A_0, DataRow A_1, int A_2, string A_3, bool A_4, bool A_5)
		{
			int num;
			int num31;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Control control = (Control)A_1["Control"];
				IL_1A:
				num2 = 3;
				ControlTypeEnum o0.__O_ooo. = control.O0.__O_ooo.;
				if (o0.__O_ooo. <= ControlTypeEnum.Gauges)
				{
					switch (o0.__O_ooo.)
					{
					case ControlTypeEnum.Label:
					case ControlTypeEnum.TextBox:
					case ControlTypeEnum.ComboBox:
					case ControlTypeEnum.NumericComboBox:
					case ControlTypeEnum.DateTimePicker:
					case ControlTypeEnum.CheckedComboBox:
					case ControlTypeEnum.DropDownBox:
					case ControlTypeEnum.TimeSpanBox:
					{
						IL_E8:
						num2 = 5;
						RenderText renderText = new RenderText();
						IL_F1:
						num2 = 6;
						renderText.Text = control.BaseControl.Text;
						IL_105:
						num2 = 7;
						renderText.X = Conversions.ToDouble(A_1["Left"]);
						IL_123:
						num2 = 8;
						renderText.Y = A_3;
						IL_133:
						num2 = 9;
						renderText.Height = Conversions.ToDouble(A_1["Height"]);
						IL_152:
						num2 = 10;
						renderText.Width = Conversions.ToDouble(A_1["Width"]);
						IL_171:
						num2 = 11;
						renderText.Style.Font = control.BaseControl.Font;
						IL_18B:
						num2 = 12;
						renderText.Style.TextColor = control.BaseControl.ForeColor;
						IL_1A5:
						num2 = 13;
						if (!A_4)
						{
							goto IL_1D7;
						}
						IL_1AC:
						num2 = 14;
						RenderEmpty renderEmpty = new RenderEmpty();
						IL_1B6:
						num2 = 15;
						renderEmpty.BreakAfter = BreakEnum.Page;
						IL_1C1:
						num2 = 16;
						A_0.Body.Children.Add(renderEmpty);
						IL_1D7:
						num2 = 17;
						ControlTypeEnum o0.__O_ooo.2 = control.O0.__O_ooo.;
						switch (o0.__O_ooo.2)
						{
						case ControlTypeEnum.Label:
						{
							IL_224:
							num2 = 19;
							C1Label c1Label = (C1Label)control.BaseControl;
							IL_234:
							num2 = 20;
							ContentAlignment textAlign = c1Label.TextAlign;
							if (textAlign <= ContentAlignment.MiddleCenter)
							{
								switch (textAlign)
								{
								case ContentAlignment.TopLeft:
									goto IL_2AD;
								case ContentAlignment.TopCenter:
									break;
								case (ContentAlignment)3:
									goto IL_2CF;
								case ContentAlignment.TopRight:
									goto IL_2BF;
								default:
									if (textAlign == ContentAlignment.MiddleLeft)
									{
										goto IL_2AD;
									}
									if (textAlign != ContentAlignment.MiddleCenter)
									{
										goto IL_2CF;
									}
									break;
								}
							}
							else if (textAlign <= ContentAlignment.BottomLeft)
							{
								if (textAlign == ContentAlignment.MiddleRight)
								{
									goto IL_2BF;
								}
								if (textAlign != ContentAlignment.BottomLeft)
								{
									goto IL_2CF;
								}
								goto IL_2AD;
							}
							else if (textAlign != ContentAlignment.BottomCenter)
							{
								if (textAlign != ContentAlignment.BottomRight)
								{
									goto IL_2CF;
								}
								goto IL_2BF;
							}
							IL_29B:
							num2 = 22;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
							goto IL_2CF;
							IL_2AD:
							num2 = 24;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
							goto IL_2CF;
							IL_2BF:
							num2 = 26;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Right;
							IL_2CF:
							num2 = 28;
							ContentAlignment textAlign2 = c1Label.TextAlign;
							if (textAlign2 > ContentAlignment.MiddleCenter)
							{
								if (textAlign2 <= ContentAlignment.BottomLeft)
								{
									if (textAlign2 == ContentAlignment.MiddleRight)
									{
										goto IL_340;
									}
									if (textAlign2 != ContentAlignment.BottomLeft)
									{
										goto IL_362;
									}
								}
								else if (textAlign2 != ContentAlignment.BottomCenter && textAlign2 != ContentAlignment.BottomRight)
								{
									goto IL_362;
								}
								IL_32E:
								num2 = 30;
								renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Bottom;
								goto IL_362;
							}
							if (textAlign2 <= ContentAlignment.TopRight)
							{
								if (textAlign2 - ContentAlignment.TopLeft > 1 && textAlign2 != ContentAlignment.TopRight)
								{
									goto IL_362;
								}
								IL_352:
								num2 = 34;
								renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Top;
								goto IL_362;
							}
							if (textAlign2 != ContentAlignment.MiddleLeft && textAlign2 != ContentAlignment.MiddleCenter)
							{
								goto IL_362;
							}
							IL_340:
							num2 = 32;
							renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
							IL_362:
							num2 = 36;
							if (!A_5)
							{
								goto IL_397;
							}
							IL_369:
							num2 = 37;
							renderText.Style.Borders.All = new LineDef(0.1, c1Label.BorderColor);
							IL_397:
							c1Label = null;
							goto IL_4E9;
						}
						case ControlTypeEnum.TextBox:
						case ControlTypeEnum.ComboBox:
						case ControlTypeEnum.NumericComboBox:
						case ControlTypeEnum.DateTimePicker:
							break;
						case ControlTypeEnum.Button:
						case ControlTypeEnum.CheckBox:
						case ControlTypeEnum.RadioButton:
						case ControlTypeEnum.TopicBar:
							goto IL_4E9;
						default:
							if (o0.__O_ooo.2 != ControlTypeEnum.DropDownBox && o0.__O_ooo.2 != ControlTypeEnum.TimeSpanBox)
							{
								goto IL_4E9;
							}
							break;
						}
						IL_39F:
						num2 = 40;
						renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
						IL_3AF:
						num2 = 41;
						C1TextBox c1TextBox = (C1TextBox)control.BaseControl;
						IL_3BF:
						num2 = 42;
						if (!c1TextBox.Multiline)
						{
							goto IL_3DD;
						}
						IL_3CB:
						num2 = 43;
						renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Top;
						goto IL_3ED;
						IL_3DD:
						num2 = 45;
						renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
						IL_3ED:
						num2 = 46;
						switch (c1TextBox.TextAlign)
						{
						case HorizontalAlignment.Left:
							IL_420:
							num2 = 50;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
							break;
						case HorizontalAlignment.Right:
							IL_432:
							num2 = 52;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Right;
							break;
						case HorizontalAlignment.Center:
							IL_40E:
							num2 = 48;
							renderText.Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
							break;
						}
						IL_442:
						num2 = 54;
						switch (c1TextBox.VerticalAlign)
						{
						case VerticalAlignEnum.Top:
							IL_463:
							num2 = 56;
							renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Top;
							break;
						case VerticalAlignEnum.Middle:
							IL_475:
							num2 = 58;
							renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
							break;
						case VerticalAlignEnum.Bottom:
							IL_487:
							num2 = 60;
							renderText.Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Bottom;
							break;
						}
						IL_497:
						num2 = 62;
						if (!A_5)
						{
							goto IL_4E6;
						}
						IL_49E:
						num2 = 63;
						renderText.Style.Padding.Left = 1;
						IL_4B8:
						num2 = 64;
						renderText.Style.Borders.All = new LineDef(0.1, c1TextBox.BorderColor);
						IL_4E6:
						c1TextBox = null;
						IL_4E9:
						num2 = 67;
						A_0.Body.Children.Add(renderText);
						goto IL_215B;
					}
					case ControlTypeEnum.Button:
					case ControlTypeEnum.TopicBar:
					case ControlTypeEnum.ListBox:
					case ControlTypeEnum.CheckedListBox:
					case ControlTypeEnum.GroupBox:
					case ControlTypeEnum.Panel:
					case ControlTypeEnum.SplitContainer:
					case ControlTypeEnum.TabControl:
					case ControlTypeEnum.TreeView:
					case ControlTypeEnum.ProgressBar:
					case ControlTypeEnum.FileManager:
					case ControlTypeEnum.NavBar:
					case ControlTypeEnum.DataList:
					case ControlTypeEnum.WebBrowser:
					case ControlTypeEnum.QRCode1:
					case ControlTypeEnum.Calendar:
					case ControlTypeEnum.TrackBar:
						goto IL_215B;
					case ControlTypeEnum.CheckBox:
					{
						IL_BC2:
						num2 = 172;
						RenderInputCheckBox renderInputCheckBox = new RenderInputCheckBox();
						IL_BCF:
						num2 = 173;
						CheckBox checkBox = (CheckBox)control.BaseControl;
						IL_BE2:
						num2 = 174;
						renderInputCheckBox.X = Conversions.ToDouble(A_1["Left"]);
						IL_C04:
						num2 = 175;
						renderInputCheckBox.Y = A_3;
						IL_C18:
						num2 = 176;
						renderInputCheckBox.Width = Conversions.ToDouble(A_1["Width"]);
						IL_C3A:
						num2 = 177;
						renderInputCheckBox.Height = Conversions.ToDouble(A_1["Height"]);
						IL_C5C:
						num2 = 178;
						renderInputCheckBox.Text = checkBox.Text;
						IL_C70:
						num2 = 179;
						renderInputCheckBox.Checked = checkBox.Checked;
						IL_C84:
						num2 = 180;
						renderInputCheckBox.CheckAlign = checkBox.CheckAlign;
						IL_C98:
						num2 = 181;
						renderInputCheckBox.ReadOnly = true;
						IL_CA6:
						num2 = 182;
						renderInputCheckBox.Style.Font = checkBox.Font;
						IL_CBF:
						num2 = 183;
						if (!A_4)
						{
							goto IL_CFD;
						}
						IL_CC9:
						num2 = 184;
						RenderEmpty renderEmpty2 = new RenderEmpty();
						IL_CD6:
						num2 = 185;
						renderEmpty2.BreakAfter = BreakEnum.Page;
						IL_CE4:
						num2 = 186;
						A_0.Body.Children.Add(renderEmpty2);
						IL_CFD:
						num2 = 187;
						A_0.Body.Children.Add(renderInputCheckBox);
						goto IL_215B;
					}
					case ControlTypeEnum.RadioButton:
					{
						IL_D1B:
						num2 = 189;
						RenderInputRadioButton renderInputRadioButton = new RenderInputRadioButton();
						IL_D28:
						num2 = 190;
						RadioButton radioButton = (RadioButton)control.BaseControl;
						IL_D3B:
						num2 = 191;
						renderInputRadioButton.X = Conversions.ToDouble(A_1["Left"]);
						IL_D5D:
						num2 = 192;
						renderInputRadioButton.Y = A_3;
						IL_D71:
						num2 = 193;
						renderInputRadioButton.Width = Conversions.ToDouble(A_1["Width"]);
						IL_D93:
						num2 = 194;
						renderInputRadioButton.Height = Conversions.ToDouble(A_1["Height"]);
						IL_DB5:
						num2 = 195;
						renderInputRadioButton.Text = radioButton.Text;
						IL_DC9:
						num2 = 196;
						renderInputRadioButton.Checked = radioButton.Checked;
						IL_DDD:
						num2 = 197;
						renderInputRadioButton.CheckAlign = radioButton.CheckAlign;
						IL_DF1:
						num2 = 198;
						renderInputRadioButton.ReadOnly = true;
						IL_DFF:
						num2 = 199;
						renderInputRadioButton.Style.Font = radioButton.Font;
						IL_E18:
						num2 = 200;
						if (!A_4)
						{
							goto IL_E56;
						}
						IL_E22:
						num2 = 201;
						RenderEmpty renderEmpty3 = new RenderEmpty();
						IL_E2F:
						num2 = 202;
						renderEmpty3.BreakAfter = BreakEnum.Page;
						IL_E3D:
						num2 = 203;
						A_0.Body.Children.Add(renderEmpty3);
						IL_E56:
						num2 = 204;
						A_0.Body.Children.Add(renderInputRadioButton);
						goto IL_215B;
					}
					case ControlTypeEnum.PictureBox:
					case ControlTypeEnum.Chart:
					case ControlTypeEnum.PictureViewer:
					case ControlTypeEnum.Painter:
						break;
					case ControlTypeEnum.ColorLabel:
					{
						IL_504:
						num2 = 69;
						RenderText renderText2 = new RenderText();
						IL_50E:
						num2 = 70;
						renderText2.Text = control.BaseControl.Text;
						IL_523:
						num2 = 71;
						renderText2.X = Conversions.ToDouble(A_1["Left"]);
						IL_542:
						num2 = 72;
						renderText2.Y = A_3;
						IL_553:
						num2 = 73;
						renderText2.Height = Conversions.ToDouble(A_1["Height"]);
						IL_572:
						num2 = 74;
						renderText2.Width = Conversions.ToDouble(A_1["Width"]);
						IL_591:
						num2 = 75;
						renderText2.Style.BackColor = control.BackColor;
						IL_5A6:
						num2 = 76;
						if (!A_4)
						{
							goto IL_5D8;
						}
						IL_5AD:
						num2 = 77;
						RenderEmpty renderEmpty4 = new RenderEmpty();
						IL_5B7:
						num2 = 78;
						renderEmpty4.BreakAfter = BreakEnum.Page;
						IL_5C2:
						num2 = 79;
						A_0.Body.Children.Add(renderEmpty4);
						IL_5D8:
						num2 = 80;
						A_0.Body.Children.Add(renderText2);
						goto IL_215B;
					}
					case ControlTypeEnum.Line:
					{
						IL_5F3:
						num2 = 82;
						LineControl lineControl = (LineControl)control.BaseControl;
						IL_603:
						num2 = 83;
						LineDef shapeLine = new LineDef((double)((float)lineControl.Thickness / SysInfo.ScreenDpiX) * 25.4, lineControl.ForeColor, (DashStyle)lineControl.DashStyle);
						IL_639:
						num2 = 84;
						double num3 = Conversions.ToDouble(A_1["Width"]);
						IL_64E:
						num2 = 85;
						double num4 = Conversions.ToDouble(A_1["Height"]);
						IL_663:
						num2 = 86;
						double num5;
						double num6;
						double value;
						double value2;
						switch (lineControl.Direction)
						{
						case LineDirectionEnum.Horizontal:
							IL_68B:
							num2 = 88;
							num5 = 0.0;
							IL_699:
							num2 = 89;
							num6 = num4 / 2.0;
							IL_6AA:
							num2 = 90;
							value = num3;
							IL_6B1:
							num2 = 91;
							value2 = num6;
							break;
						case LineDirectionEnum.Vertical:
							IL_6BD:
							num2 = 93;
							num5 = num3 / 2.0;
							IL_6CE:
							num2 = 94;
							num6 = 0.0;
							IL_6DC:
							num2 = 95;
							value = num5;
							IL_6E3:
							num2 = 96;
							value2 = num4;
							break;
						case LineDirectionEnum.DiagonalDescending:
							IL_6EC:
							num2 = 98;
							num5 = 0.0;
							IL_6FA:
							num2 = 99;
							num6 = 0.0;
							IL_708:
							num2 = 100;
							value = 0.0 + num3;
							IL_719:
							num2 = 101;
							value2 = num4;
							break;
						case LineDirectionEnum.DiagonalAscending:
							IL_722:
							num2 = 103;
							num5 = 0.0;
							IL_730:
							num2 = 104;
							num6 = num4;
							IL_737:
							num2 = 105;
							value = num3;
							IL_73E:
							num2 = 106;
							value2 = 0.0;
							break;
						}
						IL_74C:
						num2 = 108;
						RenderLine renderLine = new RenderLine(num5, num6, value, value2, shapeLine);
						IL_774:
						num2 = 109;
						renderLine.X = Conversions.ToDouble(A_1["Left"]);
						IL_793:
						num2 = 110;
						renderLine.Y = A_3;
						IL_7A4:
						num2 = 111;
						renderLine.Height = Conversions.ToDouble(A_1["Height"]);
						IL_7C3:
						num2 = 112;
						renderLine.Width = Conversions.ToDouble(A_1["Width"]);
						IL_7E2:
						num2 = 113;
						if (!A_4)
						{
							goto IL_814;
						}
						IL_7E9:
						num2 = 114;
						RenderEmpty renderEmpty5 = new RenderEmpty();
						IL_7F3:
						num2 = 115;
						renderEmpty5.BreakAfter = BreakEnum.Page;
						IL_7FE:
						num2 = 116;
						A_0.Body.Children.Add(renderEmpty5);
						IL_814:
						num2 = 117;
						A_0.Body.Children.Add(renderLine);
						goto IL_215B;
					}
					case ControlTypeEnum.BarCode:
					{
						IL_82F:
						num2 = 119;
						RenderGraphics renderGraphics = new RenderGraphics();
						IL_839:
						num2 = 120;
						renderGraphics.X = Conversions.ToDouble(A_1["Left"]);
						IL_858:
						num2 = 121;
						renderGraphics.Y = A_3;
						IL_869:
						num2 = 122;
						renderGraphics.Height = "Auto";
						IL_87D:
						num2 = 123;
						renderGraphics.Width = "Auto";
						IL_891:
						num2 = 124;
						BarCode barCode = (BarCode)control;
						IL_89C:
						num2 = 125;
						barCode.DrawOnCanvas(renderGraphics.Graphics, 0.1f, 0.1f);
						IL_8B7:
						barCode = null;
						IL_8BA:
						num2 = 127;
						if (!A_4)
						{
							goto IL_8F5;
						}
						IL_8C1:
						num2 = 128;
						RenderEmpty renderEmpty6 = new RenderEmpty();
						IL_8CE:
						num2 = 129;
						renderEmpty6.BreakAfter = BreakEnum.Page;
						IL_8DC:
						num2 = 130;
						A_0.Body.Children.Add(renderEmpty6);
						IL_8F5:
						num2 = 131;
						A_0.Body.Children.Add(renderGraphics);
						goto IL_215B;
					}
					case ControlTypeEnum.RecordGrid:
					{
						IL_E74:
						num2 = 206;
						C1FlexGrid c1FlexGrid = (C1FlexGrid)control.BaseControl;
						IL_E87:
						num2 = 207;
						RenderTable renderTable = new RenderTable();
						IL_E94:
						num2 = 208;
						renderTable.Cols.Count = 2;
						IL_EA7:
						num2 = 209;
						renderTable.Width = Conversions.ToString((double)((float)c1FlexGrid.Width / SysInfo.ScreenDpiX) * 25.4) + "mm";
						IL_EE1:
						num2 = 210;
						renderTable.CellStyle.Spacing.All = 0.7;
						IL_F06:
						num2 = 211;
						renderTable.Style.GridLines.All = new LineDef(Color.DarkGray);
						IL_F27:
						num2 = 212;
						renderTable.Style.Font = c1FlexGrid.Font;
						IL_F40:
						num2 = 213;
						renderTable.SplitHorzBehavior = SplitBehaviorEnum.SplitIfNeeded;
						IL_F4E:
						num2 = 214;
						renderTable.X = Conversions.ToDouble(A_1["Left"]);
						IL_F70:
						num2 = 215;
						renderTable.Y = A_3;
						IL_F84:
						num2 = 216;
						renderTable.Cols[0].Width = Conversions.ToString((double)((float)c1FlexGrid.Cols[0].WidthDisplay / SysInfo.ScreenDpiX) * 25.4) + "mm";
						IL_FD4:
						num2 = 217;
						renderTable.Cols[1].Width = Conversions.ToString((double)((float)(c1FlexGrid.Width - c1FlexGrid.Cols[0].WidthDisplay) / SysInfo.ScreenDpiX) * 25.4) + "mm";
						IL_102C:
						num2 = 218;
						renderTable.CellStyle.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
						IL_103F:
						num2 = 219;
						renderTable.CellStyle.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
						IL_1052:
						num2 = 220;
						int num7 = c1FlexGrid.Rows.Count - 1;
						for (int i = 0; i <= num7; i++)
						{
							IL_106D:
							num2 = 221;
							int num8;
							renderTable.Cells[num8, 0].Text = c1FlexGrid.GetDataDisplay(i, 0);
							IL_1091:
							num2 = 222;
							renderTable.Cells[num8, 1].Text = c1FlexGrid.GetDataDisplay(i, 1);
							IL_10B5:
							num2 = 223;
							num8++;
							IL_10C1:
							num2 = 224;
						}
						IL_10D3:
						num2 = 225;
						if (!A_4)
						{
							goto IL_1111;
						}
						IL_10DD:
						num2 = 226;
						RenderEmpty renderEmpty7 = new RenderEmpty();
						IL_10EA:
						num2 = 227;
						renderEmpty7.BreakAfter = BreakEnum.Page;
						IL_10F8:
						num2 = 228;
						A_0.Body.Children.Add(renderEmpty7);
						IL_1111:
						num2 = 229;
						A_0.Generate();
						IL_111E:
						num2 = 230;
						int count = A_0.Pages.Count;
						IL_1131:
						num2 = 231;
						A_0.Body.Children.Add(renderTable);
						IL_114A:
						num2 = 232;
						A_0.Generate();
						IL_1157:
						num2 = 233;
						int count2 = A_0.Pages.Count;
						IL_116A:
						num2 = 234;
						this.O_oO_0o_.oo. = this.O_oO_0o_.oo. + count2 - count;
						goto IL_215B;
					}
					default:
						if (o0.__O_ooo. != ControlTypeEnum.Gauges)
						{
							goto IL_215B;
						}
						break;
					}
				}
				else if (o0.__O_ooo. != ControlTypeEnum.Map)
				{
					if (o0.__O_ooo. != ControlTypeEnum.Table)
					{
						goto IL_215B;
					}
					IL_1187:
					num2 = 236;
					C1FlexGrid c1FlexGrid2 = (C1FlexGrid)control.BaseControl;
					IL_119A:
					num2 = 237;
					RenderTable renderTable2 = new RenderTable();
					IL_11A7:
					num2 = 238;
					Dictionary<int, int> dictionary = new Dictionary<int, int>();
					IL_11B4:
					num2 = 239;
					renderTable2.Style.Spacing.All = "0";
					IL_11D5:
					num2 = 240;
					renderTable2.Style.GridLines.All = new LineDef(c1FlexGrid2.Styles.Normal.Border.Color);
					IL_1207:
					num2 = 241;
					renderTable2.SplitHorzBehavior = SplitBehaviorEnum.SplitIfNeeded;
					IL_1215:
					num2 = 242;
					renderTable2.CellStyle.Spacing.All = 0.7;
					IL_123A:
					num2 = 243;
					renderTable2.Width = "Auto";
					IL_1251:
					num2 = 244;
					renderTable2.Style.Font = c1FlexGrid2.Font;
					IL_126A:
					num2 = 245;
					if (!A_4)
					{
						goto IL_12A8;
					}
					IL_1274:
					num2 = 246;
					RenderEmpty renderEmpty8 = new RenderEmpty();
					IL_1281:
					num2 = 247;
					renderEmpty8.BreakAfter = BreakEnum.Page;
					IL_128F:
					num2 = 248;
					A_0.Body.Children.Add(renderEmpty8);
					IL_12A8:
					num2 = 249;
					renderTable2.X = Conversions.ToDouble(A_1["Left"]);
					IL_12CA:
					num2 = 250;
					renderTable2.Y = A_3;
					IL_12DE:
					num2 = 251;
					int num9 = c1FlexGrid2.Cols.Count - 1;
					int num10;
					for (int j = 1; j <= num9; j++)
					{
						IL_12FC:
						num2 = 252;
						if (c1FlexGrid2.Cols[j].Visible)
						{
							IL_131A:
							num2 = 253;
							num10++;
							IL_1326:
							num2 = 256;
							dictionary.Add(num10, j);
							IL_1337:
							num2 = 257;
							switch (c1FlexGrid2.Cols[j].StyleDisplay.TextAlign)
							{
							case TextAlignEnum.LeftTop:
							case TextAlignEnum.LeftCenter:
							case TextAlignEnum.LeftBottom:
								IL_13B7:
								num2 = 261;
								renderTable2.Cols[num10].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
								break;
							case TextAlignEnum.CenterTop:
							case TextAlignEnum.CenterCenter:
							case TextAlignEnum.CenterBottom:
								IL_1393:
								num2 = 259;
								renderTable2.Cols[num10].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
								break;
							case TextAlignEnum.RightTop:
							case TextAlignEnum.RightCenter:
							case TextAlignEnum.RightBottom:
								IL_13DB:
								num2 = 263;
								renderTable2.Cols[num10].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Right;
								break;
							case TextAlignEnum.GeneralTop:
							case TextAlignEnum.GeneralCenter:
							case TextAlignEnum.GeneralBottom:
								IL_13FF:
								num2 = 265;
								if (c1FlexGrid2.Cols[j].DataType == typeof(string) || c1FlexGrid2.Cols[j].DataType == typeof(DateTime))
								{
									IL_1443:
									num2 = 266;
									renderTable2.Cols[num10].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
								}
								else
								{
									IL_1464:
									num2 = 268;
									renderTable2.Cols[num10].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Right;
								}
								break;
							}
							IL_1483:
							num2 = 270;
							renderTable2.Cols[num10].Width = (double)((float)c1FlexGrid2.Cols[j].WidthDisplay / SysInfo.ScreenDpiX) * 25.4;
							IL_14C6:
							num2 = 271;
							renderTable2.Cols[num10].Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
							IL_14E5:
							num2 = 272;
							renderTable2.Cols[num10].Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Center;
							IL_1509:
							num2 = 273;
							renderTable2.Cols[num10].Style.ImageAlign.AlignVert = ImageAlignVertEnum.Center;
						}
						IL_152D:
						num2 = 274;
					}
					IL_1542:
					num2 = 275;
					renderTable2.Cols[0].Width = (double)((float)c1FlexGrid2.Cols[0].WidthDisplay / SysInfo.ScreenDpiX) * 25.4;
					IL_1583:
					num2 = 276;
					renderTable2.Cols[0].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
					IL_15A1:
					num2 = 277;
					renderTable2.Cols[0].Style.TextAlignVert = C1.C1Preview.AlignVertEnum.Center;
					IL_15BF:
					num2 = 278;
					int num11 = c1FlexGrid2.Rows.Fixed - 1;
					for (int k = 0; k <= num11; k++)
					{
						IL_15DD:
						num2 = 279;
						renderTable2.Rows[k].Height = (double)((float)c1FlexGrid2.Rows[k].HeightDisplay / SysInfo.ScreenDpiY) * 25.4;
						IL_1620:
						num2 = 280;
						int num12 = num10;
						for (int l = 1; l <= num12; l++)
						{
							IL_1632:
							num2 = 281;
							int num13 = dictionary[l];
							IL_1643:
							num2 = 282;
							CellRange mergedRange = c1FlexGrid2.GetMergedRange(k, num13, false);
							IL_1657:
							num2 = 283;
							int num14 = 0;
							for (;;)
							{
								IL_1678:
								num2 = 285;
								if (mergedRange.c1 >= mergedRange.c2 || c1FlexGrid2.Cols[mergedRange.c1].Visible)
								{
									break;
								}
								IL_1662:
								num2 = 286;
								mergedRange.c1++;
							}
							IL_16A8:
							num2 = 288;
							int c = mergedRange.c1;
							int c2 = mergedRange.c2;
							for (int m = c; m <= c2; m++)
							{
								IL_16C2:
								num2 = 289;
								if (!c1FlexGrid2.Cols[m].Visible)
								{
									IL_16DD:
									num2 = 290;
									num14++;
								}
								IL_16E9:
								num2 = 291;
							}
							IL_16FB:
							num2 = 292;
							mergedRange.c2 -= num14;
							IL_1712:
							num2 = 293;
							if (mergedRange.IsSingleCell)
							{
								IL_1721:
								num2 = 294;
								renderTable2.Cells[k, l].Text = c1FlexGrid2.GetDataDisplay(k, num13);
							}
							else
							{
								IL_174C:
								num2 = 296;
								if (!(num13 > mergedRange.c1 | k > mergedRange.r1))
								{
									IL_176B:
									num2 = 298;
									renderTable2.Cells[k, l].Text = c1FlexGrid2.GetDataDisplay(k, num13);
									IL_1791:
									num2 = 299;
									renderTable2.Cells[k, l].SpanCols = mergedRange.c2 - mergedRange.c1 + 1;
									IL_17BD:
									num2 = 300;
									renderTable2.Cells[k, l].SpanRows = mergedRange.r2 - mergedRange.r1 + 1;
								}
							}
							IL_17E9:
							num2 = 301;
							CellRange cellRange = c1FlexGrid2.GetCellRange(k, num13);
							IL_17FC:
							num2 = 302;
							switch (cellRange.StyleDisplay.TextAlign)
							{
							case TextAlignEnum.LeftTop:
							case TextAlignEnum.LeftCenter:
							case TextAlignEnum.LeftBottom:
								IL_186F:
								num2 = 306;
								renderTable2.Cells[k, l].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Left;
								break;
							case TextAlignEnum.CenterTop:
							case TextAlignEnum.CenterCenter:
							case TextAlignEnum.CenterBottom:
								IL_184C:
								num2 = 304;
								renderTable2.Cells[k, l].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
								break;
							case TextAlignEnum.RightTop:
							case TextAlignEnum.RightCenter:
							case TextAlignEnum.RightBottom:
								IL_1892:
								num2 = 308;
								renderTable2.Cells[k, l].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Right;
								break;
							case TextAlignEnum.GeneralTop:
							case TextAlignEnum.GeneralCenter:
							case TextAlignEnum.GeneralBottom:
								IL_18B5:
								num2 = 310;
								renderTable2.Cells[k, l].Style.TextAlignHorz = C1.C1Preview.AlignHorzEnum.Center;
								break;
							}
							IL_18D6:
							num2 = 312;
							renderTable2.Cells[k, l].Style.TextColor = cellRange.StyleDisplay.ForeColor;
							IL_1902:
							num2 = 313;
							renderTable2.Cells[k, l].Style.BackColor = cellRange.StyleDisplay.BackColor;
							IL_192E:
							num2 = 314;
						}
						IL_1943:
						num2 = 315;
					}
					IL_1958:
					num2 = 316;
					renderTable2.RowGroups[0, c1FlexGrid2.Rows.Fixed].Header = TableHeaderEnum.All;
					IL_197D:
					num2 = 317;
					int num15 = c1FlexGrid2.Rows.Fixed;
					IL_1991:
					num2 = 318;
					int num16 = c1FlexGrid2.Rows.Count - 1;
					IL_19A7:
					num2 = 319;
					if (A_1.IsNull("MaxRows"))
					{
						goto IL_19D2;
					}
					IL_19BA:
					num2 = 320;
					int num17 = Conversions.ToInteger(A_1["MaxRows"]);
					IL_19D2:
					num2 = 321;
					if (num17 <= 0)
					{
						goto IL_1A26;
					}
					IL_19DD:
					num2 = 322;
					num15 = c1FlexGrid2.Rows.Fixed + (A_2 - 1) * num17;
					IL_19F8:
					num2 = 323;
					num16 = Math.Min(c1FlexGrid2.Rows.Fixed + A_2 * num17 - 1, c1FlexGrid2.Rows.Count - 1);
					IL_1A26:
					num2 = 324;
					int num18 = num15;
					int num19 = num16;
					for (int n = num18; n <= num19; n++)
					{
						IL_1A39:
						num2 = 325;
						int num20 = n - num15 + c1FlexGrid2.Rows.Fixed;
						IL_1A53:
						num2 = 326;
						renderTable2.Rows[num20].Height = (double)((float)c1FlexGrid2.Rows[n].HeightDisplay / SysInfo.ScreenDpiY) * 25.4;
						IL_1A96:
						num2 = 327;
						int num21;
						if (c1FlexGrid2.Rows[n].DataIndex >= 0)
						{
							IL_1AB2:
							num2 = 328;
							TableCell tableCell = renderTable2.Cells[num20, 0];
							num21 = c1FlexGrid2.Rows[n].DataIndex + 1;
							tableCell.Text = num21.ToString();
						}
						IL_1AEA:
						num2 = 329;
						num21 = num10;
						for (int num22 = 1; num22 <= num21; num22++)
						{
							IL_1AFC:
							num2 = 330;
							int num23 = dictionary[num22];
							IL_1B0D:
							num2 = 331;
							CellRange mergedRange2 = c1FlexGrid2.GetMergedRange(n, num23, false);
							IL_1B21:
							num2 = 332;
							if (mergedRange2.IsSingleCell || mergedRange2.r1 == n)
							{
								IL_1B3E:
								num2 = 333;
								CellStyle cellStyle = null;
								IL_1B47:
								num2 = 334;
								Bitmap bitmap = new Bitmap(c1FlexGrid2.Cols[num23].WidthDisplay, c1FlexGrid2.Rows[n].HeightDisplay);
								IL_1B7A:
								num2 = 335;
								Image image = null;
								IL_1B83:
								num2 = 336;
								Image image2 = null;
								IL_1B8C:
								num2 = 337;
								CheckEnum a_ = CheckEnum.None;
								IL_1B95:
								num2 = 338;
								string text = c1FlexGrid2.GetDataDisplay(n, num23, out image2, out a_);
								IL_1BAC:
								num2 = 339;
								Graphics graphics = Graphics.FromImage(bitmap);
								IL_1BBB:
								num2 = 340;
								if (c1FlexGrid2.Cols[num23].DataType == typeof(bool))
								{
									IL_1BE0:
									num2 = 341;
									image = O0_0_O__.oO.0oO_0O.(c1FlexGrid2, a_);
								}
								IL_1BF1:
								num2 = 342;
								OwnerDrawCellEventArgs ownerDrawCellEventArgs = new OwnerDrawCellEventArgs(null, graphics, n, num23, null, new Rectangle(0, 0, bitmap.Width, bitmap.Height), text, image2);
								IL_1C1F:
								num2 = 343;
								if (control.BaseControl is oO0__0Oo0)
								{
									IL_1C32:
									num2 = 344;
									oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)control.BaseControl;
									object a_2 = c1FlexGrid2;
									OwnerDrawCellEventArgs a_3 = ownerDrawCellEventArgs;
									bool a_4 = true;
									bool a_5 = true;
									bool flag = false;
									oO0__0Oo.oO.O.(a_2, a_3, a_4, a_5, ref flag);
								}
								IL_1C53:
								num2 = 345;
								graphics.Dispose();
								IL_1C60:
								num2 = 346;
								if (ownerDrawCellEventArgs.Image != null)
								{
									IL_1C6F:
									num2 = 347;
									image2 = ownerDrawCellEventArgs.Image;
								}
								IL_1C7E:
								num2 = 348;
								text = ownerDrawCellEventArgs.Text;
								IL_1C8D:
								num2 = 349;
								if (ownerDrawCellEventArgs.Style != null)
								{
									IL_1C9C:
									num2 = 350;
									cellStyle = ownerDrawCellEventArgs.Style;
								}
								IL_1CAB:
								num2 = 351;
								if (image != null)
								{
									IL_1CB5:
									num2 = 352;
									renderTable2.Cells[num20, num22].Image = image;
								}
								else
								{
									IL_1CD7:
									num2 = 354;
									if (image2 != null)
									{
										IL_1CE4:
										num2 = 355;
										if (Operators.CompareString(text, "", true) > 0)
										{
											IL_1CFD:
											num2 = 356;
											RenderImage renderImage = new RenderImage(image2);
											IL_1D0C:
											num2 = 357;
											renderImage.Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Left;
											IL_1D24:
											num2 = 358;
											renderImage.Style.ImageAlign.AlignVert = ImageAlignVertEnum.Center;
											IL_1D3C:
											num2 = 359;
											renderImage.Style.ImageAlign.StretchHorz = false;
											IL_1D54:
											num2 = 360;
											renderImage.Style.ImageAlign.StretchVert = false;
											IL_1D6C:
											num2 = 361;
											renderImage.Style.Spacing.Left = (double)(2f / SysInfo.ScreenDpiX) * 25.4;
											IL_1D9E:
											num2 = 362;
											renderImage.Style.Spacing.Right = (double)(2f / SysInfo.ScreenDpiX) * 25.4;
											IL_1DD0:
											num2 = 363;
											renderImage.Height = "parent.height";
											IL_1DE7:
											num2 = 364;
											RenderArea renderArea = new RenderArea();
											IL_1DF4:
											num2 = 365;
											RenderText renderText3 = new RenderText();
											IL_1E01:
											num2 = 366;
											renderArea.Height = "parent.height";
											IL_1E18:
											num2 = 367;
											renderArea.Stacking = StackingRulesEnum.BlockLeftToRight;
											IL_1E26:
											num2 = 368;
											renderText3.Height = "parent.height";
											IL_1E3D:
											num2 = 369;
											renderText3.Text = text;
											IL_1E4C:
											num2 = 370;
											renderArea.Children.Add(renderImage);
											IL_1E61:
											num2 = 371;
											renderArea.Children.Add(renderText3);
											IL_1E76:
											num2 = 372;
											renderTable2.Cells[num20, num22].RenderObject = renderArea;
										}
										else
										{
											IL_1E98:
											num2 = 374;
											renderTable2.Cells[num20, num22].Image = image2;
										}
									}
									else
									{
										IL_1EBA:
										num2 = 376;
										renderTable2.Cells[num20, num22].Text = text;
										IL_1ED7:
										num2 = 377;
										renderTable2.Cells[num20, num22].Style.BackgroundImage = bitmap;
										IL_1EF9:
										num2 = 378;
										if (cellStyle != null)
										{
											IL_1F03:
											num2 = 379;
											renderTable2.Cells[num20, num22].Style.TextColor = cellStyle.ForeColor;
											IL_1F2A:
											num2 = 380;
											renderTable2.Cells[num20, num22].Style.BackColor = cellStyle.BackColor;
										}
									}
								}
								IL_1F51:
								num2 = 381;
								if (!mergedRange2.IsSingleCell)
								{
									IL_1F60:
									num2 = 382;
									renderTable2.Cells[num20, num22].SpanRows = mergedRange2.r2 - mergedRange2.r1 + 1;
								}
							}
							IL_1F8C:
							num2 = 383;
						}
						IL_1FA1:
						num2 = 384;
					}
					IL_1FB6:
					num2 = 385;
					int num24 = Conversions.ToInteger(A_1["MinRows"]);
					IL_1FCE:
					num2 = 386;
					if (num24 <= 0 || num16 - num15 + 1 >= num24)
					{
						goto IL_20B9;
					}
					IL_1FEA:
					num2 = 387;
					int num25 = num24 - Math.Max(0, num16 - num15 + 1);
					IL_2002:
					num2 = 388;
					int num26 = num16 + 1;
					int num27 = num16 + num25;
					for (int num28 = num26; num28 <= num27; num28++)
					{
						IL_201A:
						num2 = 389;
						int num29 = num28 - num15 + c1FlexGrid2.Rows.Fixed;
						IL_2034:
						num2 = 390;
						renderTable2.Rows[num29].Height = (double)((float)c1FlexGrid2.Rows.DefaultSize / SysInfo.ScreenDpiY) * 25.4;
						IL_2070:
						num2 = 391;
						renderTable2.Cells[num29, 0].Text = (num28 - c1FlexGrid2.Rows.Fixed + 1).ToString();
						IL_20A4:
						num2 = 392;
					}
					IL_20B9:
					num2 = 393;
					A_0.Generate();
					IL_20C6:
					num2 = 394;
					int count3 = A_0.Pages.Count;
					IL_20D9:
					num2 = 395;
					A_0.Body.Children.Add(renderTable2);
					IL_20F2:
					num2 = 396;
					A_0.Generate();
					IL_20FF:
					num2 = 397;
					int count4 = A_0.Pages.Count;
					IL_2112:
					num2 = 398;
					this.O_oO_0o_.oo. = this.O_oO_0o_.oo. + count4 - count3;
					IL_212A:
					num2 = 399;
					if (Conversions.ToBoolean(A_1["PrintRowNumber"]))
					{
						goto IL_215B;
					}
					IL_2142:
					num2 = 400;
					renderTable2.Cols[0].Visible = false;
					goto IL_215B;
				}
				IL_913:
				num2 = 133;
				Image image3 = null;
				IL_91C:
				num2 = 134;
				RenderImage renderImage2 = new RenderImage();
				IL_929:
				num2 = 135;
				if (control.O0.__O_ooo. != ControlTypeEnum.PictureBox)
				{
					goto IL_980;
				}
				IL_939:
				num2 = 136;
				if (((PictureBox)control).BorderStyle == BorderStyle.None)
				{
					goto IL_968;
				}
				IL_94C:
				num2 = 137;
				renderImage2.Style.Borders.All = LineDef.Default;
				IL_968:
				num2 = 138;
				image3 = ((PictureBox)control).Image;
				goto IL_A5C;
				IL_980:
				num2 = 140;
				if (control.O0.__O_ooo. != ControlTypeEnum.Chart)
				{
					goto IL_9A8;
				}
				IL_990:
				num2 = 141;
				image3 = ((Chart)control).GetImage();
				goto IL_A5C;
				IL_9A8:
				num2 = 143;
				if (control.O0.__O_ooo. != ControlTypeEnum.Painter)
				{
					goto IL_9D0;
				}
				IL_9B8:
				num2 = 144;
				image3 = ((Painter)control).Image;
				goto IL_A5C;
				IL_9D0:
				num2 = 146;
				if (control.O0.__O_ooo. != ControlTypeEnum.PictureViewer)
				{
					goto IL_9FF;
				}
				IL_9E0:
				num2 = 147;
				image3 = ((PictureViewer)control.BaseControl).C1PictureBox1.Image;
				goto IL_A5C;
				IL_9FF:
				num2 = 149;
				if (control.O0.__O_ooo. != ControlTypeEnum.Gauges)
				{
					goto IL_A29;
				}
				IL_A0F:
				num2 = 150;
				image3 = ((oO0O)control.BaseControl).GetImage();
				goto IL_A5C;
				IL_A29:
				num2 = 152;
				if (control.O0.__O_ooo. != ControlTypeEnum.Map)
				{
					goto IL_A5C;
				}
				IL_A39:
				num2 = 153;
				GeoMap geoMap = (GeoMap)control.BaseControl;
				IL_A4C:
				num2 = 154;
				image3 = geoMap.GetBitmap(false);
				IL_A5C:
				num2 = 155;
				IL_A65:
				num2 = 156;
				renderImage2.Image = image3;
				IL_A74:
				num2 = 157;
				renderImage2.X = Conversions.ToDouble(A_1["Left"]);
				IL_A96:
				num2 = 158;
				renderImage2.Y = A_3;
				IL_AAA:
				num2 = 159;
				renderImage2.Style.ImageAlign.AlignHorz = ImageAlignHorzEnum.Center;
				IL_AC2:
				num2 = 160;
				renderImage2.Style.ImageAlign.AlignVert = ImageAlignVertEnum.Center;
				IL_ADA:
				num2 = 161;
				renderImage2.Style.ImageAlign.StretchHorz = true;
				IL_AF2:
				num2 = 162;
				renderImage2.Style.ImageAlign.StretchVert = true;
				IL_B0A:
				num2 = 163;
				renderImage2.Style.ImageAlign.KeepAspectRatio = true;
				IL_B22:
				num2 = 164;
				renderImage2.Height = Conversions.ToDouble(A_1["Height"]);
				IL_B44:
				num2 = 165;
				renderImage2.Width = Conversions.ToDouble(A_1["Width"]);
				IL_B66:
				num2 = 166;
				if (!A_4)
				{
					goto IL_BA4;
				}
				IL_B70:
				num2 = 167;
				RenderEmpty renderEmpty9 = new RenderEmpty();
				IL_B7D:
				num2 = 168;
				renderEmpty9.BreakAfter = BreakEnum.Page;
				IL_B8B:
				num2 = 169;
				A_0.Body.Children.Add(renderEmpty9);
				IL_BA4:
				num2 = 170;
				A_0.Body.Children.Add(renderImage2);
				IL_215B:
				goto IL_27F5;
				IL_2160:
				int num30 = num31 + 1;
				num31 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num30);
				IL_27B6:
				goto IL_27EA;
				IL_27B8:
				num31 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_27C8:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num31 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_27B8;
			}
			IL_27EA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_27F5:
			if (num31 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x001A9A08 File Offset: 0x001A7C08
		public void Select()
		{
			if (this.Pane.CanFocus)
			{
				this.Pane.Focus();
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003CD3 RID: 15571 RVA: 0x001A9A24 File Offset: 0x001A7C24
		[o_00__("2112")]
		public DropDownBox DropDownBox
		{
			get
			{
				DropDownBox result;
				if (this.Pane == null || this.Pane.oO0_o_._. == null)
				{
					result = null;
				}
				else
				{
					result = new DropDownBox(this.Pane.oO0_o_._.);
				}
				return result;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06003CD4 RID: 15572 RVA: 0x001A9A5C File Offset: 0x001A7C5C
		[o_00__("2704")]
		public Table DropTable
		{
			get
			{
				return this.Pane.oO0_o_._.;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003CD5 RID: 15573 RVA: 0x001A9A69 File Offset: 0x001A7C69
		[o_00__("2704")]
		public Col DropCol
		{
			get
			{
				return this.Pane.oO0_o_._.;
			}
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x001A9A78 File Offset: 0x001A7C78
		[o_00__("2217")]
		public void DisableXButton()
		{
			Form baseForm = this.BaseForm;
			if (baseForm != null)
			{
				ShareLibriay.RemoveXButton((int)baseForm.Handle);
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x06003CD7 RID: 15575 RVA: 0x001A9AA0 File Offset: 0x001A7CA0
		internal string mmname
		{
			get
			{
				return "窗口," + this.Name;
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x06003CD8 RID: 15576 RVA: 0x001A9AB2 File Offset: 0x001A7CB2
		[o_00__("2442")]
		public ChildrenCollection children
		{
			get
			{
				return O_0_OoOoO.o0O0Oo_O.oOO0.(this.Pane);
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x06003CD9 RID: 15577 RVA: 0x001A9AC0 File Offset: 0x001A7CC0
		// (set) Token: 0x06003CDA RID: 15578 RVA: 0x001A9B28 File Offset: 0x001A7D28
		[o_00__("2500")]
		public string AcceptButton
		{
			get
			{
				string result;
				if (this.Pane.FindForm() != Main.O0.oOO00. && this.Pane.FindForm().AcceptButton != null && this.Pane.FindForm().AcceptButton is Button)
				{
					result = ((Button)this.Pane.FindForm().AcceptButton).Name;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.Pane.FindForm() != Main.O0.oOO00.)
				{
					Control control = this.O.0oOO000_0.(this.Pane.Controls, value);
					if (control != null && control is Button)
					{
						this.Pane.FindForm().AcceptButton = (Button)control.BaseControl;
					}
				}
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06003CDB RID: 15579 RVA: 0x001A9B80 File Offset: 0x001A7D80
		// (set) Token: 0x06003CDC RID: 15580 RVA: 0x001A9BE8 File Offset: 0x001A7DE8
		[o_00__("2501")]
		public string CancelButton
		{
			get
			{
				string result;
				if (this.Pane.FindForm() != Main.O0.oOO00. && this.Pane.FindForm().CancelButton != null && this.Pane.FindForm().CancelButton is Button)
				{
					result = ((Button)this.Pane.FindForm().CancelButton).Name;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (this.Pane.FindForm() != Main.O0.oOO00.)
				{
					Control control = this.O.0oOO000_0.(this.Pane.Controls, value);
					if (control != null && control is Button)
					{
						this.Pane.FindForm().CancelButton = (Button)control.BaseControl;
					}
				}
			}
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x001A9C40 File Offset: 0x001A7E40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetTheme(string theme, bool Form)
		{
			if (Form)
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(theme, new object[]
				{
					this,
					this.Panel
				});
			}
			try
			{
				foreach (Control control in this.Controls)
				{
					if (!(control.BaseControl is oO0__0Oo0) && Operators.CompareString(Main.O0.oOO00..o0_O._oO00_0O.(control.BaseControl), "(none)", true) != 0)
					{
						control.Theme = theme;
					}
				}
			}
			finally
			{
				IEnumerator<Control> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x001A9CDC File Offset: 0x001A7EDC
		[o_00__("3305")]
		public void SetTheme(string theme)
		{
			this.SetTheme(theme, false);
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x06003CDF RID: 15583 RVA: 0x001A9CE6 File Offset: 0x001A7EE6
		// (set) Token: 0x06003CE0 RID: 15584 RVA: 0x001A9CF8 File Offset: 0x001A7EF8
		public ToolTipIcon ShowToolTipIcon
		{
			get
			{
				return this.Pane.ToolTip1.ToolTipIcon;
			}
			set
			{
				this.Pane.ToolTip1.ToolTipIcon = value;
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x06003CE1 RID: 15585 RVA: 0x001A9D0B File Offset: 0x001A7F0B
		// (set) Token: 0x06003CE2 RID: 15586 RVA: 0x001A9D1D File Offset: 0x001A7F1D
		public string TootlTipTitle
		{
			get
			{
				return this.Pane.ToolTip1.ToolTipTitle;
			}
			set
			{
				this.Pane.ToolTip1.ToolTipTitle = value;
			}
		}

		// Token: 0x17000D56 RID: 3414
		// (get) Token: 0x06003CE3 RID: 15587 RVA: 0x001A9D30 File Offset: 0x001A7F30
		// (set) Token: 0x06003CE4 RID: 15588 RVA: 0x001A9D42 File Offset: 0x001A7F42
		public bool ToolTipBalloon
		{
			get
			{
				return this.Pane.ToolTip1.IsBalloon;
			}
			set
			{
				this.Pane.ToolTip1.IsBalloon = value;
			}
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x001A9D55 File Offset: 0x001A7F55
		[o_00__("2677")]
		public void ClearErrors()
		{
			this.Pane.ErrorProvider1.Clear();
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x001A9D67 File Offset: 0x001A7F67
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOoOoo.oOO00.();
			this.Pane.oO0_o_._. = null;
			this.Pane.oO0_o_._. = null;
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x001A9D88 File Offset: 0x001A7F88
		internal void <<EMPTY_NAME>>()
		{
			if (this.Pane.FindForm() != null)
			{
				try
				{
					foreach (Control control in this.o_oOOo0.O..Keys)
					{
						((O_OooOo0_)control).OO_O.0O.(this.o_oOOo0.O.[control]);
					}
				}
				finally
				{
					Dictionary<Control, string>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.o_oOOo0.O..Clear();
			}
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x001A9E08 File Offset: 0x001A8008
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Pane.FindForm() != null)
			{
				FormEventArgs formEventArgs = new FormEventArgs(this);
				string a_ = "SizeChanged_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					formEventArgs
				}, true, this.mmname, false);
			}
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x001A9E68 File Offset: 0x001A8068
		internal void <<EMPTY_NAME>>()
		{
			this.O0_o_O.oOo..Clear();
			this.o_oOOo0.O. = null;
			DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				this.oOOo0OOO_o_.O0.["Key"].ToString(),
				oooOo.OO_0.000OO_.
			});
			if (dataRow != null)
			{
				string a_ = dataRow["Config"].ToString();
				o_oOOO0__0 o_oOOO0__ = new o_oOOO0__0(a_, this);
				o_oOOO0__.O0._Oo__OOO.();
				this.O0_o_O.oOo. = o_oOOO0__.O0._Oo__OOO.;
				List<string> list = new List<string>();
				list.AddRange(this.O0_o_O.oOo..Keys);
				for (int i = list.Count - 1; i >= 0; i += -1)
				{
					ToolStrip toolStrip = this.O0_o_O.oOo.[list[i]];
					if (!(toolStrip is ContextMenuStrip))
					{
						this.Pane.Controls.Add(toolStrip);
					}
				}
				this.o_oOOo0.O. = new StripCollection(this.O0_o_O.oOo., this);
			}
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x001A9F75 File Offset: 0x001A8175
		private ToolStrip <<EMPTY_NAME>>(ToolStripItem A_0)
		{
			while (A_0.OwnerItem != null && !(A_0.OwnerItem is ToolStripOverflowButton))
			{
				A_0 = A_0.OwnerItem;
			}
			ToolStrip owner = A_0.Owner;
			return A_0.Owner;
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x001A9FA4 File Offset: 0x001A81A4
		internal void <<EMPTY_NAME>>(object A_0, ToolStripItemClickedEventArgs A_1)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.ClickedItem is ToolStripSplitButton)
				{
					goto IL_313;
				}
				IL_19:
				num2 = 4;
				if (OO_00oOO.Forms.ActiveForm == null)
				{
					goto IL_75;
				}
				IL_27:
				num2 = 5;
				Control control = (Control)OO_00oOO.Forms.ActiveForm.ActiveControl;
				IL_3F:
				num2 = 6;
				if (control == null)
				{
					goto IL_75;
				}
				IL_45:
				num2 = 7;
				Control baseControl = control.BaseControl;
				IL_50:
				num2 = 8;
				if (!(baseControl is C1TextBox))
				{
					goto IL_6B;
				}
				IL_5B:
				num2 = 9;
				((C1TextBox)baseControl).UpdateValueWithCurrentText();
				IL_6B:
				num2 = 10;
				control.WriteValue();
				IL_75:
				num2 = 11;
				if (this.Pane.FindForm() != Main.O0.oOO00.)
				{
					goto IL_F6;
				}
				IL_8A:
				num2 = 12;
				if (Main.O0.oOO00..ActiveControl == null)
				{
					goto IL_F6;
				}
				IL_99:
				num2 = 13;
				if (!(Main.O0.oOO00..ActiveControl is C1TextBox))
				{
					goto IL_F6;
				}
				IL_AD:
				num2 = 14;
				C1TextBox c1TextBox = (C1TextBox)Main.O0.oOO00..ActiveControl;
				IL_C1:
				num2 = 15;
				c1TextBox.UpdateValueWithCurrentText();
				IL_CC:
				num2 = 16;
				if (c1TextBox.DataBindings.Count <= 0)
				{
					goto IL_F3;
				}
				IL_DE:
				num2 = 17;
				c1TextBox.DataBindings[0].WriteValue();
				IL_F3:
				c1TextBox = null;
				IL_F6:
				num2 = 19;
				if (this.Pane == null || this.Pane.Disposing || this.Pane.IsDisposed || !this.Opened || this.Pane.ActiveControl == null)
				{
					goto IL_171;
				}
				IL_130:
				num2 = 20;
				Control control2 = (Control)this.ActiveControl;
				IL_140:
				num2 = 21;
				if (control2 == null)
				{
					goto IL_171;
				}
				IL_147:
				num2 = 22;
				if (!(control2.BaseControl is C1FlexGrid))
				{
					goto IL_171;
				}
				IL_158:
				num2 = 23;
				if (!((C1FlexGrid)control2.BaseControl).FinishEditing())
				{
					goto IL_313;
				}
				IL_171:
				num2 = 25;
				ToolStrip a_ = this.O_.0OO_.(A_1.ClickedItem);
				IL_181:
				num2 = 26;
				ToolStripItem ownerItem = A_1.ClickedItem.OwnerItem;
				IL_191:
				num2 = 27;
				StripItemEventArgs stripItemEventArgs = new StripItemEventArgs(a_, A_1.ClickedItem, ownerItem, this);
				IL_1A5:
				num2 = 28;
				string a_2 = "ItemClick_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				IL_1C9:
				num2 = 29;
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_2, new object[]
				{
					stripItemEventArgs
				}, true, this.mmname, false);
				IL_1ED:
				num2 = 30;
				if (this.Pane == null || this.Pane.Disposing || this.Pane.IsDisposed || !this.Opened || this.Pane.ActiveControl == null)
				{
					goto IL_313;
				}
				IL_236:
				num2 = 31;
				Control control3 = (Control)this.ActiveControl;
				IL_246:
				num2 = 32;
				if (control3 == null)
				{
					goto IL_313;
				}
				IL_250:
				num2 = 33;
				if (!(control3.BaseControl is C1TextBox))
				{
					goto IL_313;
				}
				IL_264:
				num2 = 34;
				this.StopRedraw();
				IL_26D:
				num2 = 35;
				int num3 = -1;
				IL_273:
				num2 = 36;
				int length = -1;
				IL_279:
				num2 = 37;
				if (!(control3.BaseControl is C1TextBox))
				{
					goto IL_2B6;
				}
				IL_28A:
				num2 = 38;
				C1TextBox c1TextBox2 = (C1TextBox)control3.BaseControl;
				IL_29B:
				num2 = 39;
				num3 = c1TextBox2.SelectionStart;
				IL_2A7:
				num2 = 40;
				length = c1TextBox2.SelectionLength;
				IL_2B3:
				c1TextBox2 = null;
				IL_2B6:
				num2 = 42;
				control3.Enabled = false;
				IL_2C1:
				num2 = 43;
				control3.Enabled = true;
				IL_2CC:
				num2 = 44;
				control3.Select();
				IL_2D6:
				num2 = 45;
				if (num3 < 0)
				{
					goto IL_300;
				}
				IL_2DE:
				num2 = 46;
				C1TextBox c1TextBox3 = (C1TextBox)control3.BaseControl;
				IL_2EF:
				num2 = 47;
				c1TextBox3.Select(num3, length);
				IL_2FD:
				c1TextBox3 = null;
				IL_300:
				num2 = 49;
				control3.Select();
				IL_30A:
				num2 = 50;
				this.ResumeRedraw();
				IL_313:
				goto IL_431;
				IL_318:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_3F2:
				goto IL_426;
				IL_3F4:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_404:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_3F4;
			}
			IL_426:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_431:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x001AA408 File Offset: 0x001A8608
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0oOO000_0.((ToolStripItem)A_0);
			ToolStripItem ownerItem = ((ToolStripItem)A_0).OwnerItem;
			StripItemEventArgs stripItemEventArgs = new StripItemEventArgs(this.O.0oOO000_0.((ToolStripItem)A_0), (ToolStripItem)A_0, ownerItem, this);
			string a_ = "ItemMouseEnter_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				stripItemEventArgs
			}, true, this.mmname, false);
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x001AA488 File Offset: 0x001A8688
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0oOO000_0.((ToolStripItem)A_0);
			ToolStripItem ownerItem = ((ToolStripItem)A_0).OwnerItem;
			StripItemEventArgs stripItemEventArgs = new StripItemEventArgs(this.O.0oOO000_0.((ToolStripItem)A_0), (ToolStripItem)A_0, ownerItem, this);
			string a_ = "ItemMouseLeave_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				stripItemEventArgs
			}, true, this.mmname, false);
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x001AA508 File Offset: 0x001A8708
		internal void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0oOO000_0.((ToolStripItem)A_0);
			ToolStripItem ownerItem = ((ToolStripItem)A_0).OwnerItem;
			StripItemEventArgs stripItemEventArgs = new StripItemEventArgs(this.O.0oOO000_0.((ToolStripItem)A_0), (ToolStripItem)A_0, ownerItem, this);
			string a_ = "ItemMouseHover_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
			{
				stripItemEventArgs
			}, true, this.mmname, false);
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x001AA588 File Offset: 0x001A8788
		private ToolStrip <<EMPTY_NAME>>(ToolStripItem A_0)
		{
			while (A_0.Owner == null || A_0.OwnerItem != null)
			{
				if (A_0.OwnerItem == null)
				{
					return null;
				}
				A_0 = A_0.OwnerItem;
			}
			return A_0.Owner;
		}

		// Token: 0x17000D57 RID: 3415
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x001AA5C3 File Offset: 0x001A87C3
		[o_00__("Strips")]
		public StripCollection Strips
		{
			get
			{
				if (this.o_oOOo0.O. == null)
				{
					this.o_oOOo0.O. = new StripCollection(this.O0_o_O.oOo., this);
				}
				return this.o_oOOo0.O.;
			}
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x001AA5E8 File Offset: 0x001A87E8
		internal void <<EMPTY_NAME>>()
		{
			List<ListView> list = new List<ListView>();
			try
			{
				foreach (Control control in this.Controls)
				{
					control.BaseControl.Tag = "";
					if (control.BaseControl is C1TopicBar)
					{
						C1TopicBar c1TopicBar = (C1TopicBar)control.BaseControl;
						c1TopicBar.Visible = true;
						if (c1TopicBar.Pages.Count > 0)
						{
							c1TopicBar.Pages[0].PageVisible = true;
						}
					}
					else if (control.BaseControl is ListView)
					{
						list.Add((ListView)control.BaseControl);
					}
				}
			}
			finally
			{
				IEnumerator<Control> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			try
			{
				foreach (ListView listView in list)
				{
					listView.Enabled = false;
					listView.Parent.Controls.Remove(listView);
				}
			}
			finally
			{
				List<ListView>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			this.Pane.ActiveControl = null;
			Application.DoEvents();
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x001AA710 File Offset: 0x001A8910
		internal void <<EMPTY_NAME>>()
		{
			this.StopRedraw();
			Main.O0.oOO00..O.O_____00.(this.Panel.Controls);
			try
			{
				foreach (ToolStrip toolStrip in this.O0_o_O.oOo..Values)
				{
					Main.O0.oOO00..O.O_____00.(new object[]
					{
						toolStrip
					});
				}
			}
			finally
			{
				Dictionary<string, ToolStrip>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				foreach (Control control in this.Controls)
				{
					if (control is PictureBox)
					{
						((PictureBox)control).ImageFile = "";
					}
					this.oO00_0_o.o0.(control.BaseControl);
				}
			}
			finally
			{
				IEnumerator<Control> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x001AA7EC File Offset: 0x001A89EC
		private void <<EMPTY_NAME>>(Control A_0)
		{
			if (!(A_0 is oO0__0Oo0))
			{
				if (A_0 is C1Chart)
				{
					A_0.Click -= this.O0oO_.o0o_.;
					A_0.DoubleClick -= this.O000._.;
					A_0.MouseHover -= this.O_o.OO00.;
					A_0.MouseMove -= this.O_O0o__oo.0oO.;
					A_0.MouseDown -= this.OOo_o_o_.OOo.;
					A_0.MouseUp -= this.OO.OO0oooo0.;
					((C1Chart)A_0).ShowTooltip -= this.OO.OO0oooo0.;
				}
				else
				{
					A_0.Enter -= this.oOOoOo_o_O._O.;
					A_0.Leave -= this.oO_OooO_.0_Oo_.;
					A_0.Validating -= this.O0_0__0o._00o.;
					A_0.KeyPress -= this.O0___OOO._.;
					A_0.KeyDown -= this.O_.00O0OoOOo.;
					A_0.KeyUp -= this.O0___OOO._.;
					A_0.Click -= this.O0O_0O.oOO_oO.;
					A_0.MouseClick -= this.O.oo0o.;
					A_0.DoubleClick -= this.O_00_.o0.;
					A_0.MouseEnter -= this.o_0o_.0.;
					A_0.MouseLeave -= this.o0O__._o0O.;
					A_0.MouseHover -= this.ooo_.O.;
					A_0.MouseMove -= this.oo_O.0O0Oo.;
					A_0.MouseDown -= this.OO0oo.Oo0o0.;
					A_0.MouseUp -= this.o_OO._O_.;
				}
				if (A_0 is C1TextBox)
				{
					C1TextBox c1TextBox = (C1TextBox)A_0;
					c1TextBox.Formatting -= this.O0O_._o___OO__.;
					c1TextBox.Parsing -= this.O0O_._o___OO__.;
				}
				if (A_0 is C1Label)
				{
					((C1Label)A_0).Formatting -= this.O0O_._o___OO__.;
				}
				if (A_0 is C1NumericEdit)
				{
					C1NumericEdit c1NumericEdit = (C1NumericEdit)A_0;
					c1NumericEdit.TextChanged -= this.O00.0_o0.;
					c1NumericEdit.ValueChanged -= this.Ooo0_oOoOo.O.;
					return;
				}
				if (A_0 is o0O0o0Oo)
				{
					o0O0o0Oo o0O0o0Oo = (o0O0o0Oo)A_0;
					o0O0o0Oo.TextChanged -= this.O00.0_o0.;
					o0O0o0Oo.ValueChanged -= this.Ooo0_oOoOo.O.;
					return;
				}
				if (A_0 is o00)
				{
					((o00)A_0).ValueChanged -= this.Ooo0_oOoOo.O.;
					return;
				}
				if (A_0 is o_O00O____o0_)
				{
					((o_O00O____o0_)A_0).ValueChanged -= this.Ooo0_oOoOo.O.;
					return;
				}
				if (A_0 is Ooo_0ooo_)
				{
					if (!(A_0 is oO_))
					{
						Ooo_0ooo_ ooo_0ooo_ = (Ooo_0ooo_)A_0;
						ooo_0ooo_.TextChanged -= this.O00.0_o0.;
						ooo_0ooo_.ValueChanged -= this.Ooo0_oOoOo.O.;
						return;
					}
				}
				else
				{
					if (A_0 is CustomColorLabel)
					{
						((CustomColorLabel)A_0).BackColorChanged -= this.Ooo0_oOoOo.O.;
						return;
					}
					if (A_0 is o0O0o0Oo)
					{
						o0O0o0Oo o0O0o0Oo2 = (o0O0o0Oo)A_0;
						o0O0o0Oo2.TextChanged -= this.O00.0_o0.;
						o0O0o0Oo2.ValueChanged -= this.Ooo0_oOoOo.O.;
						if (o0O0o0Oo2.Oo__o0O0Ooo.0. != null)
						{
							o0O0o0Oo2.DropDownForm = null;
							Main.O0.oOO00..O.O_____00.(new object[]
							{
								o0O0o0Oo2.Oo__o0O0Ooo.0..O0oO__o.OooOo.()
							});
							o0O0o0Oo2.Oo__o0O0Ooo.0..Controls.Clear();
							o0O0o0Oo2.Oo__o0O0Ooo.0..Close();
							o0O0o0Oo2.Oo__o0O0Ooo.0..Dispose();
							o0O0o0Oo2.Oo__o0O0Ooo.0. = null;
						}
						return;
					}
					if (A_0 is OoOO_O__oo)
					{
						OoOO_O__oo ooOO_O__oo = (OoOO_O__oo)A_0;
						ooOO_O__oo.TextChanged -= this.O00.0_o0.;
						ooOO_O__oo.ValueChanged -= this.Ooo0_oOoOo.O.;
						ooOO_O__oo.UpDownButtonClick -= this.O0_0__0o._00o.;
						ooOO_O__oo.ModalButtonClick -= this.OOo0_._0O.;
						return;
					}
					if (A_0 is oo00o0o_00O)
					{
						oo00o0o_00O oo00o0o_00O = (oo00o0o_00O)A_0;
						oo00o0o_00O.TextChanged -= this.O00.0_o0.;
						oo00o0o_00O.ValueChanged -= this.Ooo0_oOoOo.O.;
						oo00o0o_00O.OO_o.oo0.(new oo00o0o_00O.oOO0o0___(this.o.oOo_.));
						oo00o0o_00O.ooo_o._0O_0o0. = null;
						return;
					}
					if (A_0 is O_0Oo_00o)
					{
						O_0Oo_00o o_0Oo_00o = (O_0Oo_00o)A_0;
						o_0Oo_00o.TextChanged -= this.O00.0_o0.;
						o_0Oo_00o.ValueChanged -= this.Ooo0_oOoOo.O.;
						o_0Oo_00o.o__oo.0_0_oO_O.(new O_0Oo_00o.OOoO(this.o.oOo_.));
						o_0Oo_00o.o__oo.0_0_oO_O.(new O_0Oo_00o.O_0_O0_oO(this.O0___OOO._.));
						return;
					}
					if (A_0 is CustomCheckedListBox)
					{
						CustomCheckedListBox customCheckedListBox = (CustomCheckedListBox)A_0;
						customCheckedListBox.SelectedIndexChanged -= this.o.oOo_.;
						customCheckedListBox.Format -= this.O0___OOO._.;
						customCheckedListBox.ItemCheck -= this.O_.00O0OoOOo.;
						return;
					}
					if (A_0 is CustomListBox)
					{
						CustomListBox customListBox = (CustomListBox)A_0;
						customListBox.SelectedIndexChanged -= this.o.oOo_.;
						customListBox.o_O.OoO_. = null;
						return;
					}
					if (A_0 is CustomCheckBox)
					{
						((CheckBox)A_0).CheckedChanged -= this.Oo.Oo0oooo0_.;
						return;
					}
					if (A_0 is O0o0oOooOo_)
					{
						((O0o0oOooOo_)A_0).CheckedChanged -= this.Oo.Oo0oooo0_.;
						return;
					}
					if (A_0 is SplitContainer)
					{
						((SplitContainer)A_0).SplitterMoved -= this.o0.o_0O_.;
						return;
					}
					if (A_0 is C1DockingTab)
					{
						C1DockingTab c1DockingTab = (C1DockingTab)A_0;
						c1DockingTab.SelectedIndexChanged -= this.o.oOo_.;
						c1DockingTab.SelectedIndexChanging -= this.oo_o.0o.;
						return;
					}
					if (A_0 is oo_0oo00_)
					{
						((oo_0oo00_)A_0).SelectedPanelChanged -= this.o.oOo_.;
						return;
					}
					if (A_0 is TreeView)
					{
						TreeView treeView = (TreeView)A_0;
						treeView.AfterSelect -= this.o0Oo00O._o_0.;
						treeView.AfterLabelEdit -= this.o0oooO0Ooo.o.;
						treeView.BeforeLabelEdit -= this.oo0.OoOoo.;
						treeView.AfterCheck -= this.ooO_O0.OOOoo_.;
						treeView.BeforeSelect -= this.o_Oo0o.OOOO.;
						treeView.AfterExpand -= this.OO_Oo0.O.;
						treeView.AfterCollapse -= this.Oo___.o.;
						treeView.BeforeExpand -= this.oo0.OoOoo.;
						treeView.NodeMouseClick -= this.o_OO._O_.;
						treeView.NodeMouseDoubleClick -= this.O.o0O_O.;
						treeView.NodeMouseHover -= this.O.o0O_O.;
						return;
					}
					if (A_0 is O0o__o_0O_)
					{
						ListView listView = (ListView)A_0;
						listView.RetrieveVirtualItem -= this.O0Ooo.ooo.;
						listView.CacheVirtualItems -= this.Oo0._0o.;
						listView.ItemActivate -= this.Oo0O00_o000_.0.;
						listView.BeforeLabelEdit -= this.Oo0._0o.;
						listView.AfterLabelEdit -= this.o0oooO0Ooo.o.;
						listView.ItemSelectionChanged -= this.O0___OOO._.;
						listView.ItemCheck -= this.ooO0O_O.0o.;
						listView.ItemChecked -= this.ooO0O_O.0o.;
						listView.DrawSubItem -= this.O0O_._o___OO__.;
						listView.DrawColumnHeader -= this.O0O_._o___OO__.;
						return;
					}
					if (A_0 is C1TopicBar)
					{
						C1TopicBar c1TopicBar = (C1TopicBar)A_0;
						c1TopicBar.LinkClick -= this.O0_0__0o._00o.;
						c1TopicBar.PageCollapsed -= this.o0.o0oOO.;
						c1TopicBar.PageExpanded -= this.oo_o.0o.;
						return;
					}
					if (A_0 is MonthCalendar)
					{
						MonthCalendar monthCalendar = (MonthCalendar)A_0;
						monthCalendar.DateChanged -= this.OO._oo_.;
						monthCalendar.DateSelected -= this.O0O_._o___OO__.;
						return;
					}
					if (A_0 is O0_00_OO)
					{
						((O0_00_OO)A_0).Scroll -= this.OOo0OO0Ooo.o.;
						return;
					}
					if (A_0 is Panel)
					{
						((Panel)A_0).Scroll -= this.Oo.__00.;
						return;
					}
					if (A_0 is oO0O)
					{
						C1Gauge c1Gauge = (C1Gauge)A_0;
						c1Gauge.ItemClick -= this.ooo_0_0o_.0O0.;
						c1Gauge.ItemDoubleClick -= this.OO_.OO_O_.;
						c1Gauge.ItemStateChanged -= this.o0O.O0oo_o00OO.;
						c1Gauge.ItemMouseDown -= this.O0_o0O_.0.;
						c1Gauge.ItemMouseUp -= this.o0O.O0oo_o00OO.;
						c1Gauge.ItemMouseEnter -= this.O0_o0O_.0.;
						c1Gauge.ItemMouseLeave -= this.oOoO_.0o_.;
						c1Gauge.ItemMouseMove -= this.oOoO_.0o_.;
						try
						{
							foreach (object obj in ((C1Gauge)A_0).Gauges)
							{
								C1GaugeBase c1GaugeBase = (C1GaugeBase)obj;
								c1GaugeBase.PointerDragMove -= this.OO_.o.;
								c1GaugeBase.PointerDragBegin -= this.o_00o0O0._O__O.;
								c1GaugeBase.PointerDragEnd -= this.O00_.OO__0.;
								c1GaugeBase.PointerDragCancel -= this.Oo.__00.;
								c1GaugeBase.ItemClick -= this.ooo_0_0o_.0O0.;
								c1GaugeBase.ItemDoubleClick -= this.OO_.OO_O_.;
								c1GaugeBase.ItemStateChanged -= this.o0O.O0oo_o00OO.;
								c1GaugeBase.ItemMouseDown -= this.O0_o0O_.0.;
								c1GaugeBase.ItemMouseUp -= this.o0O.O0oo_o00OO.;
								c1GaugeBase.ItemMouseEnter -= this.O0_o0O_.0.;
								c1GaugeBase.ItemMouseLeave -= this.oOoO_.0o_.;
								c1GaugeBase.ItemMouseMove -= this.oOoO_.0o_.;
								c1GaugeBase.FormatLabel -= this.o0o.00OO.;
								c1GaugeBase.PointerValueChanged -= this.oOoO_.0o_.;
							}
							return;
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
					if (A_0 is GanttView)
					{
						GanttView ganttView = (GanttView)A_0;
						((ToolStrip)ganttView.Controls[4]).ItemClicked -= this.o0o.00OO.;
						ganttView.AfterEditTask -= this.o0Oo00O._o_0.;
						ganttView.BeforeEditTask -= this.OO_Oo0.O.;
						ganttView.BeforeRemoveTask -= this.Oo0._0o.;
						ganttView.BeforeRemoveTask -= this.Oo0._0o.;
						ganttView.TaskBarTooltip -= this.oo_o.0o.;
						ganttView.BeforeMoveTasks -= this.oo0.OoOoo.;
						ganttView.TaskBarClick -= this.oo_o.0o.;
						ganttView.PaintDay -= this.O.o0O_O.;
						ganttView.SelectedIndexChanged -= this.ooo_0_0o_.0O0.;
						return;
					}
					if (A_0 is GeoMap)
					{
						GeoMap geoMap = (GeoMap)A_0;
						geoMap.ZoomChanged -= this.O0.___OOoo0oO.;
						geoMap.CenterChanged -= this.oO_O.0O0.;
						return;
					}
					if (A_0 is WebViewer)
					{
						WebViewer webViewer = (WebViewer)A_0;
						webViewer.oOOo0___._.();
						webViewer.CoreWebView2InitializationCompleted -= this.O0_0__0o._00o.;
						webViewer.ZoomFactorChanged -= this.oOo.___0.;
						if (webViewer.CoreWebView2 != null)
						{
							webViewer.Stop();
							webViewer.CoreWebView2.NavigationStarting -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.NavigationCompleted -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.ContentLoading -= this.O0_0__0o._00o.;
							webViewer.CoreWebView2.SourceChanged -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.DOMContentLoaded -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.ScriptDialogOpening -= this.OO0._oooOO.;
							webViewer.CoreWebView2.StatusBarTextChanged -= this.O.oO0O_.;
							webViewer.CoreWebView2.ContextMenuRequested -= this.O0_0__0o._00o.;
							webViewer.CoreWebView2.HistoryChanged -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.WebMessageReceived -= this.OO0._oooOO.;
							webViewer.CoreWebView2.NewWindowRequested -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.WebResourceRequested -= this.OO0._oooOO.;
							webViewer.CoreWebView2.WebResourceResponseReceived -= this.OO0._oooOO.;
							webViewer.CoreWebView2.SaveAsUIShowing -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.DownloadStarting -= this.O0o.0Oo0_ooOo_.;
							webViewer.CoreWebView2.PermissionRequested -= this.O0o.0Oo0_ooOo_.;
						}
					}
				}
			}
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x001AB4EC File Offset: 0x001A96EC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (A_0 is C1TextBox)
			{
				this.O0_0__0o._00o.((C1TextBox)A_0);
			}
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x001AB504 File Offset: 0x001A9704
		private void <<EMPTY_NAME>>(Control A_0)
		{
			Control control = oooO0.O_0.Oo_00.(A_0);
			if (control != null)
			{
				O_OoO o_OoO = A_0 as O_OoO;
				if (o_OoO != null)
				{
					if (!o_OoO.OO_o.__O.())
					{
						o_OoO.OO_o.__O.(true);
						control.WriteValue();
						o_OoO.OO_o.__O.(false);
						return;
					}
				}
				else
				{
					control.WriteValue();
				}
			}
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x001AB548 File Offset: 0x001A9748
		private void <<EMPTY_NAME>>(object A_0, C1SizerLightEventArgs A_1)
		{
			Control control = A_1.Control;
			if (control != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "ResizingControl_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				A_1.Cancel = controlEventArgs.Cancel;
			}
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x001AB5C4 File Offset: 0x001A97C4
		private void <<EMPTY_NAME>>(object A_0, C1SizerLightEventArgs A_1)
		{
			Control control = A_1.Control;
			if (control != null)
			{
				ControlEventArgs controlEventArgs = new ControlEventArgs(control, this);
				string a_ = "ResizingFont_" + Conversions.ToString(this.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(this.O0_o_O.oOo., a_, new object[]
				{
					controlEventArgs
				}, false, this.mmname + "," + control.Name, false);
				A_1.Cancel = controlEventArgs.Cancel;
			}
		}

		// Token: 0x17000D58 RID: 3416
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x001AB63E File Offset: 0x001A983E
		// (set) Token: 0x06003CF9 RID: 15609 RVA: 0x001AB646 File Offset: 0x001A9846
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string MenuTheme
		{
			get
			{
				return this.o0.OOoO_oo.;
			}
			set
			{
				this.o0.OOoO_oo. = value;
			}
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x001AB64F File Offset: 0x001A984F
		[CompilerGenerated]
		private void b()
		{
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(this.a));
			}
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x001AB66F File Offset: 0x001A986F
		[CompilerGenerated]
		private void a()
		{
			this.Close();
		}

		// Token: 0x040018D0 RID: 6352
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x040018D1 RID: 6353
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040018D2 RID: 6354
		[AccessedThroughProperty("Pane")]
		[CompilerGenerated]
		private FormPanel <<EMPTY_NAME>>;

		// Token: 0x040018D3 RID: 6355
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018D4 RID: 6356
		private FormStyleEnum <<EMPTY_NAME>>;

		// Token: 0x040018D5 RID: 6357
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018D6 RID: 6358
		private string <<EMPTY_NAME>>;

		// Token: 0x040018D7 RID: 6359
		private FormStartPosition <<EMPTY_NAME>>;

		// Token: 0x040018D8 RID: 6360
		private int <<EMPTY_NAME>>;

		// Token: 0x040018D9 RID: 6361
		private int <<EMPTY_NAME>>;

		// Token: 0x040018DA RID: 6362
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018DB RID: 6363
		private DockAreaEnum <<EMPTY_NAME>>;

		// Token: 0x040018DC RID: 6364
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018DD RID: 6365
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018DE RID: 6366
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018DF RID: 6367
		private string <<EMPTY_NAME>>;

		// Token: 0x040018E0 RID: 6368
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E1 RID: 6369
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E2 RID: 6370
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E3 RID: 6371
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E4 RID: 6372
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E5 RID: 6373
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018E6 RID: 6374
		private static ScriptControl <<EMPTY_NAME>>;

		// Token: 0x040018E7 RID: 6375
		[AccessedThroughProperty("Timer")]
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x040018E8 RID: 6376
		private int <<EMPTY_NAME>>;

		// Token: 0x040018E9 RID: 6377
		private string <<EMPTY_NAME>>;

		// Token: 0x040018EA RID: 6378
		private PrintPageProperty <<EMPTY_NAME>>;

		// Token: 0x040018EB RID: 6379
		private ControlCollection <<EMPTY_NAME>>;

		// Token: 0x040018EC RID: 6380
		private string <<EMPTY_NAME>>;

		// Token: 0x040018ED RID: 6381
		private int <<EMPTY_NAME>>;

		// Token: 0x040018EE RID: 6382
		private bool <<EMPTY_NAME>>;

		// Token: 0x040018EF RID: 6383
		internal string <<EMPTY_NAME>>;

		// Token: 0x040018F0 RID: 6384
		internal Dictionary<Control, string> <<EMPTY_NAME>>;

		// Token: 0x040018F1 RID: 6385
		internal C1DockingTab <<EMPTY_NAME>>;

		// Token: 0x040018F2 RID: 6386
		private TabAlignment <<EMPTY_NAME>>;

		// Token: 0x040018F3 RID: 6387
		internal Assembly <<EMPTY_NAME>>;

		// Token: 0x040018F4 RID: 6388
		internal Dictionary<string, ToolStrip> <<EMPTY_NAME>>;

		// Token: 0x040018F5 RID: 6389
		internal StripCollection <<EMPTY_NAME>>;

		// Token: 0x040018F6 RID: 6390
		internal Control <<EMPTY_NAME>>;

		// Token: 0x040018F7 RID: 6391
		internal string <<EMPTY_NAME>>;

		// Token: 0x040018F8 RID: 6392
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040018F9 RID: 6393
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040018FA RID: 6394
		[AccessedThroughProperty("sizer")]
		[CompilerGenerated]
		private C1SizerLight <<EMPTY_NAME>>;

		// Token: 0x040018FB RID: 6395
		private static string a = "";

		// Token: 0x040018FC RID: 6396
		private static string b = "";

		// Token: 0x040018FD RID: 6397
		private static DataRow a;

		// Token: 0x040018FE RID: 6398
		private static string c = "(";

		// Token: 0x040018FF RID: 6399
		private static string d = ")";

		// Token: 0x04001900 RID: 6400
		private static string e;

		// Token: 0x04001901 RID: 6401
		private static int a = 7;

		// Token: 0x04001902 RID: 6402
		private static string f;

		// Token: 0x04001903 RID: 6403
		private static bool a;

		// Token: 0x04001904 RID: 6404
		private static bool b = false;

		// Token: 0x04001905 RID: 6405
		private string <<EMPTY_NAME>>;

		// Token: 0x04001906 RID: 6406
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001907 RID: 6407
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001908 RID: 6408
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001909 RID: 6409
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400190A RID: 6410
		private string <<EMPTY_NAME>>;

		// Token: 0x0200050E RID: 1294
		[CompilerGenerated]
		internal sealed class g
		{
			// Token: 0x06005523 RID: 21795 RVA: 0x00220CAC File Offset: 0x0021EEAC
			internal void a()
			{
				if (OO_00oOO.BaseMainForm != null)
				{
					OO_00oOO.BaseMainForm.Invoke((this.a == null) ? (this.a = new $UNNAMED_TYPE$(this.b)) : this.a);
				}
			}

			// Token: 0x06005524 RID: 21796 RVA: 0x00220CF0 File Offset: 0x0021EEF0
			internal void b()
			{
				if (this.a.Length == 0)
				{
					this.a.Open(int.MaxValue, int.MaxValue);
					return;
				}
				if (this.a.Length == 2)
				{
					int x = Conversions.ToInteger(this.a[0]);
					int y = Conversions.ToInteger(this.a[1]);
					this.a.Open(x, y);
				}
			}

			// Token: 0x040021F1 RID: 8689
			public object[] a;

			// Token: 0x040021F2 RID: 8690
			public Form a;

			// Token: 0x040021F3 RID: 8691
			public $UNNAMED_TYPE$ a;
		}

		// Token: 0x02000511 RID: 1297
		[CompilerGenerated]
		internal sealed class f
		{
			// Token: 0x0600552A RID: 21802 RVA: 0x00220F34 File Offset: 0x0021F134
			internal void a()
			{
				if (OO_00oOO.BaseMainForm != null)
				{
					OO_00oOO.BaseMainForm.Invoke((this.a == null) ? (this.a = new $UNNAMED_TYPE$(this.b)) : this.a);
				}
			}

			// Token: 0x0600552B RID: 21803 RVA: 0x00220F78 File Offset: 0x0021F178
			internal void b()
			{
				Point location = this.a.BaseForm.Location;
				this.a.BaseForm.Location = new Point(location.X + this.a, location.Y + this.b);
			}

			// Token: 0x040021FD RID: 8701
			public int a;

			// Token: 0x040021FE RID: 8702
			public int b;

			// Token: 0x040021FF RID: 8703
			public Form a;

			// Token: 0x04002200 RID: 8704
			public $UNNAMED_TYPE$ a;
		}

		// Token: 0x02000513 RID: 1299
		[CompilerGenerated]
		internal sealed class b
		{
			// Token: 0x0600552F RID: 21807 RVA: 0x002210D4 File Offset: 0x0021F2D4
			internal void a()
			{
				if (OO_00oOO.BaseMainForm != null)
				{
					OO_00oOO.BaseMainForm.Invoke((this.a == null) ? (this.a = new $UNNAMED_TYPE$(this.b)) : this.a);
				}
			}

			// Token: 0x06005530 RID: 21808 RVA: 0x00221118 File Offset: 0x0021F318
			internal void b()
			{
				if (this.a.Length == 0)
				{
					this.a.Show(int.MaxValue, int.MaxValue);
					return;
				}
				if (this.a.Length == 2)
				{
					int x = Conversions.ToInteger(this.a[0]);
					int y = Conversions.ToInteger(this.a[1]);
					this.a.Show(x, y);
				}
			}

			// Token: 0x04002207 RID: 8711
			public object[] a;

			// Token: 0x04002208 RID: 8712
			public Form a;

			// Token: 0x04002209 RID: 8713
			public $UNNAMED_TYPE$ a;
		}

		// Token: 0x02000515 RID: 1301
		[CompilerGenerated]
		internal sealed class e
		{
			// Token: 0x06005534 RID: 21812 RVA: 0x0022127C File Offset: 0x0021F47C
			internal void a(object A_0, object A_1)
			{
				if ((DateTime.Now - this.a).TotalSeconds >= 1.0)
				{
					this.a = DateTime.Now;
					this.a.a = "DownloadProgressChanged_" + Conversions.ToString(this.a.a.Tag);
					DownloadStateChangedEventArgs downloadStateChangedEventArgs = new DownloadStateChangedEventArgs(this.a.a, this.a.a, this.a.a);
					O00O0_oo_.OOoo0_00.O0o_O.(this.a.a.O0_o_O.oOo., this.a.a, new object[]
					{
						downloadStateChangedEventArgs
					}, false, this.a.a.mmname + "," + this.a.a.Name, false);
				}
			}

			// Token: 0x06005535 RID: 21813 RVA: 0x00221364 File Offset: 0x0021F564
			internal void b(object A_0, object A_1)
			{
				if (this.a.a.State == CoreWebView2DownloadState.Completed || (this.a.a.State == CoreWebView2DownloadState.Interrupted && !this.a.a.CanResume))
				{
					EventHandler<object> eventHandler = null;
					if (this.a.a.O_oOO._o0o0..TryRemove(this.a.a, out eventHandler))
					{
						this.a.a.BytesReceivedChanged -= this.a;
					}
					if (this.a.a.O_0._O..TryRemove(this.a.a, out eventHandler))
					{
						this.a.a.StateChanged -= this.b;
					}
					if (this.a.a.O_0._O..ContainsKey(this.a.a))
					{
						this.a.a.O_0._O.[this.a.a].SetResult(0);
						TaskCompletionSource<int> taskCompletionSource = null;
						this.a.a.O_0._O..TryRemove(this.a.a, out taskCompletionSource);
					}
				}
				this.a.a = "DownloadStateChanged_" + Conversions.ToString(this.a.a.Tag);
				DownloadStateChangedEventArgs downloadStateChangedEventArgs = new DownloadStateChangedEventArgs(this.a.a, this.a.a, this.a.a);
				O00O0_oo_.OOoo0_00.O0o_O.(this.a.a.O0_o_O.oOo., this.a.a, new object[]
				{
					downloadStateChangedEventArgs
				}, false, this.a.a.mmname + "," + this.a.a.Name, false);
			}

			// Token: 0x0400220F RID: 8719
			public DateTime a;

			// Token: 0x04002210 RID: 8720
			public EventHandler<object> a;

			// Token: 0x04002211 RID: 8721
			public EventHandler<object> b;

			// Token: 0x04002212 RID: 8722
			public Form.c a;
		}

		// Token: 0x02000516 RID: 1302
		[CompilerGenerated]
		internal sealed class c
		{
			// Token: 0x04002213 RID: 8723
			public string a;

			// Token: 0x04002214 RID: 8724
			public WebViewer a;

			// Token: 0x04002215 RID: 8725
			public CoreWebView2DownloadOperation a;

			// Token: 0x04002216 RID: 8726
			public Form a;
		}
	}
}
