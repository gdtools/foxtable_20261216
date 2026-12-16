using System;
using System.Data.OleDb;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ADODB;
using ADOX;
using DPFP;
using DPFP.Capture;
using DPFP.Processing;
using DPFP.Verification;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200025E RID: 606
	internal class oOO_oOoO : DPFP.Capture.EventHandler
	{
		// Token: 0x06001CBF RID: 7359 RVA: 0x000C5EE8 File Offset: 0x000C40E8
		internal void <<EMPTY_NAME>>()
		{
			if (this.o_.OOO_. != null)
			{
				this.o_.OOO_..StopCapture();
			}
			this.o_.OOO_. = null;
			this.o_.OOO_. = null;
			this.o_.OOO_. = false;
			if (!OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "finger.lic"))
			{
				CatalogClass catalogClass = new CatalogClass();
				((_Catalog)catalogClass).Create(OooOOoOOo.oo0OOooO0_o0._.(O00O0_oo_.Ooo_Oo.O0ooO.() + "finger.lic"));
				Table table = new TableClass();
				Index index = new IndexClass();
				table.Name = "~TMPCLPFinger";
				table.Columns.Append("SN", ADOX.DataTypeEnum.adVarWChar, 48);
				table.Columns.Append("RG", ADOX.DataTypeEnum.adVarWChar, 48);
				index.Name = "PrimaryKey";
				index.Columns.Append("SN", ADOX.DataTypeEnum.adVarWChar, 0);
				index.PrimaryKey = true;
				index.Unique = true;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				((_Catalog)catalogClass).Tables.Append(table);
				((Connection)((_Catalog)catalogClass).ActiveConnection).Close();
			}
			OleDbConnection oleDbConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(O00O0_oo_.Ooo_Oo.O0ooO.() + "finger.lic"));
			OleDbCommand oleDbCommand = new OleDbCommand();
			oleDbCommand.Connection = oleDbConnection;
			ReadersCollection readersCollection;
			try
			{
				readersCollection = new ReadersCollection();
			}
			catch (Exception ex)
			{
				MessageBox.Show("请安装指纹仪驱动程序！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (readersCollection.Count == 0)
			{
				MessageBox.Show("没有检测到指纹仪！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			int num = readersCollection.Count - 1;
			int num2 = 0;
			if (num2 <= num)
			{
				this.o_.OOO_. = readersCollection[num2];
				oleDbCommand.CommandText = "select rg from [~TMPCLPFinger] where sn = '" + this.o_.OOO_..SerialNumber + "'";
				string text = "";
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				oOO_oOoO.oo0o oo0o = new oOO_oOoO.oo0o();
				if (objectValue != null)
				{
					text = objectValue.ToString();
				}
				if (Operators.CompareString(text, "", true) == 0 || !oo0o.linkfinger(this.o_.OOO_..SerialNumber, text))
				{
					o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0 o_u3000_u3000_u3000_u3002_u3002_u3000_u3002_u3002_ = new o\u3000\u3000\u3000\u3002\u3002\u3000\u3002\u3002_0();
					o_u3000_u3000_u3000_u3002_u3002_u3000_u3002_u3002_.Oo0__O_.Ooo00.().Text = this.o_.OOO_..SerialNumber;
					while (o_u3000_u3000_u3000_u3002_u3002_u3000_u3002_u3002_.ShowDialog() != DialogResult.Cancel)
					{
						text = o_u3000_u3000_u3000_u3002_u3002_u3000_u3002_u3002_.o.o0O0O_O0OOo.().Text.Trim();
						if (oo0o.linkfinger(this.o_.OOO_..SerialNumber, text))
						{
							oleDbConnection.Open();
							oleDbCommand.CommandText = "Delete  from [~TMPCLPFinger] where sn = '" + this.o_.OOO_..SerialNumber + "'";
							oleDbCommand.ExecuteNonQuery();
							oleDbCommand.CommandText = string.Concat(new string[]
							{
								"Insert into [~TMPCLPFinger] (SN,RG) Values('",
								this.o_.OOO_..SerialNumber,
								"','",
								text,
								"')"
							});
							oleDbCommand.ExecuteNonQuery();
							oleDbConnection.Close();
							goto IL_306;
						}
						MessageBox.Show("请输入正确的激活码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					this.o_.OOO_. = null;
					return;
				}
				IL_306:
				this.o_.OOO_. = new Capture(this.o_.OOO_..SerialNumber);
				if (this.o_.OOO_. != null)
				{
					this.o_.OOO_..EventHandler = this;
					this.o_.OOO_..StartCapture();
				}
				this.o_.OOO_. = true;
			}
			if (!this.o_.OOO_.)
			{
				this.o_.OOO_. = null;
				MessageBox.Show("没有找到指定型号的指纹仪！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		// Token: 0x06001CC0 RID: 7360 RVA: 0x000C6274 File Offset: 0x000C4474
		public void <<EMPTY_NAME>>()
		{
			if (this.o_.OOO_. != null)
			{
				this.o_.OOO_..StopCapture();
			}
			this.o_.OOO_. = null;
			this.o_.OOO_. = null;
			this.o_.OOO_. = false;
		}

		// Token: 0x06001CC1 RID: 7361 RVA: 0x000C62A0 File Offset: 0x000C44A0
		public string <<EMPTY_NAME>>()
		{
			this.O00._0_OO__. = true;
			if (this.o_.OOO_. == null)
			{
				this.o_.OOO_. = new Enrollment();
			}
			this.o_.OOO_..Clear();
			OO\u3002\u3000\u3000 oo_u3002_u3000_u = new OO\u3002\u3000\u3000();
			this.o_.OOO_. = oo_u3002_u3000_u;
			string result = "";
			if (oo_u3002_u3000_u.ShowDialog() == DialogResult.OK)
			{
				byte[] inArray = new byte[101];
				this.o_.OOO_..Template.Serialize(ref inArray);
				result = Convert.ToBase64String(inArray);
			}
			this.o_.OOO_..Clear();
			this.o_.OOO_..Close();
			this.o_.OOO_. = null;
			this.O00._0_OO__. = false;
			return result;
		}

		// Token: 0x06001CC2 RID: 7362 RVA: 0x000C6338 File Offset: 0x000C4538
		public bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.o_.OOO_. == null)
			{
				this.o_.OOO_. = new Verification();
			}
			Verification.Result result = new Verification.Result();
			byte[] arrayOfBytes = Convert.FromBase64String(A_0);
			byte[] arrayOfBytes2 = Convert.FromBase64String(A_1);
			Template template = new Template();
			FeatureSet featureSet = new FeatureSet();
			template.DeSerialize(arrayOfBytes);
			featureSet.DeSerialize(arrayOfBytes2);
			this.o_.OOO_..Verify(featureSet, template, ref result);
			return result.Verified;
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x000C639E File Offset: 0x000C459E
		public bool <<EMPTY_NAME>>()
		{
			return this.o_.OOO_.;
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x000C63A8 File Offset: 0x000C45A8
		public string <<EMPTY_NAME>>()
		{
			string result;
			if (this.o_____.Ooo_.())
			{
				result = this.o_.OOO_..SerialNumber;
			}
			else
			{
				result = "";
			}
			return result;
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x000C63D4 File Offset: 0x000C45D4
		protected Bitmap <<EMPTY_NAME>>(Sample A_0)
		{
			SampleConversion sampleConversion = new SampleConversion();
			Bitmap result = null;
			sampleConversion.ConvertToPicture(A_0, ref result);
			return result;
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x000C63F4 File Offset: 0x000C45F4
		protected FeatureSet <<EMPTY_NAME>>(Sample A_0, DataPurpose A_1, ref CaptureFeedback A_2)
		{
			FeatureExtraction featureExtraction = new FeatureExtraction();
			FeatureSet featureSet = new FeatureSet();
			featureExtraction.CreateFeatureSet(A_0, A_1, ref A_2, ref featureSet);
			FeatureSet result;
			if (A_2 == CaptureFeedback.Good)
			{
				result = featureSet;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x000C6424 File Offset: 0x000C4624
		public void <<EMPTY_NAME>>(object A_0, string A_1, Sample A_2)
		{
			if (this.O00._0_OO__.)
			{
				Bitmap original = this.o_____.Ooo_.(A_2);
				PictureBox pictureBox = this.o_.OOO_..O0.0o0O___0O_.();
				pictureBox.Image = new Bitmap(original, pictureBox.Size);
				CaptureFeedback captureFeedback = CaptureFeedback.None;
				FeatureSet featureSet = this.o_____.Ooo_.(A_2, DataPurpose.Enrollment, ref captureFeedback);
				if (featureSet != null)
				{
					try
					{
						this.o_.OOO_..AddFeatures(featureSet);
						this.o_.OOO_..OOo00o.O__0o. = this.o_.OOO_..OOo00o.O__0o. + 1;
						string name = Enum.GetName(typeof(CaptureFeedback), captureFeedback);
						if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
						{
							OO_00oOO.BaseMainForm.Invoke(new oO0_00O(this.OOO.o_0oo0oOO.), new object[]
							{
								name
							});
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show("指纹模板采集失败！", "提示", MessageBoxButtons.OK);
						return;
					}
					Enrollment.Status templateStatus = this.o_.OOO_..TemplateStatus;
					if (templateStatus == Enrollment.Status.Failed)
					{
						this.o_.OOO_..DialogResult = DialogResult.Cancel;
						return;
					}
					if (templateStatus == Enrollment.Status.Ready)
					{
						this.o_.OOO_..DialogResult = DialogResult.OK;
						return;
					}
				}
			}
			else
			{
				CaptureFeedback captureFeedback2 = CaptureFeedback.None;
				FeatureSet featureSet2 = this.o_____.Ooo_.(A_2, DataPurpose.Verification, ref captureFeedback2);
				if (featureSet2 != null)
				{
					byte[] inArray = new byte[101];
					featureSet2.Serialize(ref inArray);
					string text = Convert.ToBase64String(inArray);
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(new oOoOO_(this.o_____.Ooo_.), new object[]
						{
							text,
							A_2
						});
					}
				}
			}
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x000C65B8 File Offset: 0x000C47B8
		private void <<EMPTY_NAME>>(string A_0, Sample A_1)
		{
			FingerCaptureEventArgs fingerCaptureEventArgs = new FingerCaptureEventArgs(A_0, A_1);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "FingerCapture", new object[]
			{
				fingerCaptureEventArgs
			}, false, "项目", false);
		}

		// Token: 0x06001CC9 RID: 7369 RVA: 0x000C65EE File Offset: 0x000C47EE
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o_.OOO_..oO_O.OO_0.().Text = A_0;
		}

		// Token: 0x06001CCA RID: 7370 RVA: 0x000C6601 File Offset: 0x000C4801
		private void <<EMPTY_NAME>>(string A_0)
		{
			this.o_.OOO_..O.O_OOO.().Text = A_0;
		}

		// Token: 0x06001CCB RID: 7371 RVA: 0x000C6614 File Offset: 0x000C4814
		public void <<EMPTY_NAME>>(object A_0, string A_1)
		{
			if (this.O00._0_OO__. && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new oO0_00O(this.O.o_O__0o.), new object[]
				{
					"手指离开"
				});
			}
		}

		// Token: 0x06001CCC RID: 7372 RVA: 0x000C6664 File Offset: 0x000C4864
		public void <<EMPTY_NAME>>(object A_0, string A_1)
		{
			if (this.O00._0_OO__. && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new oO0_00O(this.O.o_O__0o.), new object[]
				{
					"手指接触"
				});
			}
		}

		// Token: 0x06001CCD RID: 7373 RVA: 0x000C66B1 File Offset: 0x000C48B1
		public void <<EMPTY_NAME>>(object A_0, string A_1)
		{
		}

		// Token: 0x06001CCE RID: 7374 RVA: 0x000C66B3 File Offset: 0x000C48B3
		public void <<EMPTY_NAME>>(object A_0, string A_1)
		{
		}

		// Token: 0x06001CCF RID: 7375 RVA: 0x000C66B5 File Offset: 0x000C48B5
		public void <<EMPTY_NAME>>(object A_0, string A_1, CaptureFeedback A_2)
		{
		}

		// Token: 0x04000C2D RID: 3117
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C2E RID: 3118
		private Capture <<EMPTY_NAME>>;

		// Token: 0x04000C2F RID: 3119
		private ReaderDescription <<EMPTY_NAME>>;

		// Token: 0x04000C30 RID: 3120
		private Enrollment <<EMPTY_NAME>>;

		// Token: 0x04000C31 RID: 3121
		private Verification <<EMPTY_NAME>>;

		// Token: 0x04000C32 RID: 3122
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C33 RID: 3123
		private OO\u3002\u3000\u3000 <<EMPTY_NAME>>;

		// Token: 0x0200025F RID: 607
		private class oo0o
		{
			// Token: 0x06001CD1 RID: 7377 RVA: 0x000C66C0 File Offset: 0x000C48C0
			internal bool linkfinger(string sn, string rg)
			{
				int num;
				bool result;
				int num5;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					IL_09:
					num2 = 3;
					this.o_o00.OO. = sn;
					IL_12:
					num2 = 4;
					this.o.0O0O_0o00_O. = Strings.Left(this.o_o00.OO., 4);
					IL_26:
					num2 = 5;
					this.OOo_Oo_O.o. = Strings.Right(this.o_o00.OO., 4);
					IL_3A:
					num2 = 6;
					this.o.00o0. = o__Oo__OOO0_.EncryptText(this.o_o00.OO., this.o.0O0O_0o00_O., this.OOo_Oo_O.o.);
					IL_59:
					num2 = 7;
					this.o.00o0. = o__Oo__OOO0_.o__0__.o0o0O_.(this.o.00o0., this.o.0O0O_0o00_O., this.OOo_Oo_O.o.);
					IL_78:
					num2 = 8;
					this.o.00o0. = O_0_O_00_.oO0o._oo0oO.(this.o_o00.OO.);
					IL_8B:
					num2 = 9;
					this.OOo_o00_.OO. = this.o.00o0..ToCharArray();
					IL_9F:
					num2 = 10;
					this.o0.o_OoO. = rg;
					IL_A9:
					num2 = 11;
					this.o0.o_OoO. = this.o0.o_OoO..Replace("-", "");
					IL_C7:
					num2 = 12;
					if (this.o0.o_OoO..Length != 16)
					{
						goto IL_310;
					}
					IL_DC:
					num2 = 13;
					int num3 = 0;
					do
					{
						IL_E2:
						num2 = 14;
						this.OOo_o00_.OO. = (int)this.OOo_o00_.OO.[num3];
						IL_F4:
						num2 = 15;
						this.oO___Oo._0. = (int)this.OOo_o00_.OO.[num3 + 15];
						IL_109:
						num2 = 16;
						this.o_O___o.0_0o0o. += Conversions.ToString((this.OOo_o00_.OO. + this.oO___Oo._0.) % 10);
						IL_132:
						num2 = 17;
						num3++;
					}
					while (num3 <= 15);
					IL_141:
					num2 = 18;
					this.Ooo.o_0o__O. = Conversions.ToInteger(this.o_O___o.0_0o0o..Substring(0, 4));
					IL_15C:
					num2 = 19;
					this.OoO.O_o_. = Conversions.ToInteger(this.o_O___o.0_0o0o..Substring(4, 4));
					IL_177:
					num2 = 20;
					this.o._0oo. = Conversions.ToInteger(this.o_O___o.0_0o0o..Substring(8, 4));
					IL_192:
					num2 = 21;
					this.OOO__o.O0O. = Conversions.ToInteger(this.o_O___o.0_0o0o..Substring(12, 4));
					IL_1AE:
					num2 = 22;
					this.OOo0_.00o. = Conversions.ToInteger(this.o0.o_OoO..Substring(0, 4));
					IL_1C9:
					num2 = 23;
					this.OO_0.O0oo0__O. = Conversions.ToInteger(this.o0.o_OoO..Substring(4, 4));
					IL_1E4:
					num2 = 24;
					this.o_.oo. = Conversions.ToInteger(this.o0.o_OoO..Substring(8, 4));
					IL_1FF:
					num2 = 25;
					this.O_OOO.00. = Conversions.ToInteger(this.o0.o_OoO..Substring(12, 4));
					IL_21B:
					num2 = 26;
					if ((this.OOo0_.00o. ^ this.OoO.O_o_.) == this.Ooo.o_0o__O. || (this.OOo0_.00o. + 10000 ^ this.OoO.O_o_.) == this.Ooo.o_0o__O.)
					{
						goto IL_258;
					}
					IL_24E:
					num2 = 27;
					result = false;
					goto IL_315;
					IL_258:
					num2 = 28;
					if ((this.OO_0.O0oo0__O. ^ this.OoO.O_o_.) == this.OOo0_.00o. || (this.OO_0.O0oo0__O. + 10000 ^ this.OoO.O_o_.) == this.OOo0_.00o.)
					{
						goto IL_295;
					}
					IL_28B:
					num2 = 29;
					result = false;
					goto IL_315;
					IL_295:
					num2 = 30;
					if ((this.o_.oo. ^ this.o._0oo.) == this.OO_0.O0oo0__O. || (this.o_.oo. + 10000 ^ this.o._0oo.) == this.OO_0.O0oo0__O.)
					{
						goto IL_2CF;
					}
					IL_2C8:
					num2 = 31;
					result = false;
					goto IL_315;
					IL_2CF:
					num2 = 32;
					if (this.O_OOO.00. == this.OOO__o.O0O. + this.o._0oo. || this.O_OOO.00. + 9999 == this.OOO__o.O0O. + this.o._0oo.)
					{
						goto IL_309;
					}
					IL_302:
					num2 = 33;
					result = false;
					goto IL_315;
					IL_309:
					num2 = 34;
					result = true;
					goto IL_315;
					IL_310:
					num2 = 36;
					result = false;
					IL_315:
					goto IL_3FB;
					IL_31A:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_3BC:
					goto IL_3F0;
					IL_3BE:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_3CE:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_3BE;
				}
				IL_3F0:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_3FB:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x04000C34 RID: 3124
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C35 RID: 3125
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C36 RID: 3126
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C37 RID: 3127
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C38 RID: 3128
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C39 RID: 3129
			private char[] <<EMPTY_NAME>>;

			// Token: 0x04000C3A RID: 3130
			private string <<EMPTY_NAME>>;

			// Token: 0x04000C3B RID: 3131
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C3C RID: 3132
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C3D RID: 3133
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C3E RID: 3134
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C3F RID: 3135
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C40 RID: 3136
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C41 RID: 3137
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C42 RID: 3138
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C43 RID: 3139
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C44 RID: 3140
			private int <<EMPTY_NAME>>;

			// Token: 0x04000C45 RID: 3141
			private string <<EMPTY_NAME>>;
		}
	}
}
