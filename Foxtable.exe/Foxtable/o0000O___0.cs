using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D2 RID: 466
	[StandardModule]
	internal sealed class o0000O___0
	{
		// Token: 0x0600165B RID: 5723 RVA: 0x0009B354 File Offset: 0x00099554
		internal static void <<EMPTY_NAME>>()
		{
			try
			{
				bool flag = false;
				List<IMClient> list = new List<IMClient>();
				List<UDPClient> list2 = new List<UDPClient>();
				if (OO_00oOO.IMServers.Count > 0)
				{
					try
					{
						foreach (IMServer imserver in OO_00oOO.IMServers.Values)
						{
							if (!imserver.o0.o0_O.)
							{
								if (imserver.o0OO.oo..Count > 0)
								{
									flag = true;
									o0000O___0.O_00o._O.(imserver);
								}
								List<string> list3 = new List<string>();
								object o0OO.oo. = imserver.o0OO.oo.;
								lock (o0OO.oo.)
								{
									try
									{
										foreach (o000_Oo o000_Oo in imserver.o0OO.oo..Values)
										{
											if (o000_Oo.o__.o_O_.())
											{
												list3.Add(o000_Oo.o0o_.__0_O.());
											}
										}
									}
									finally
									{
										Dictionary<string, o000_Oo>.ValueCollection.Enumerator enumerator2;
										((IDisposable)enumerator2).Dispose();
									}
								}
								try
								{
									foreach (string key in list3)
									{
										o000_Oo o000_Oo2 = imserver.o0OO.oo.[key];
										if (o000_Oo2.o__.o_O_.() == SendTypeEnum.AutoFile)
										{
											AfterSendFileEventArgs afterSendFileEventArgs = new AfterSendFileEventArgs(o000_Oo2.O0Oo000.__., o000_Oo2.OoO.0_o__O_o_o., o000_Oo2.oOOooo.0O_O_.());
											O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_AfterSendFile", new object[]
											{
												afterSendFileEventArgs
											}, true, "项目", false);
										}
									}
								}
								finally
								{
									List<string>.Enumerator enumerator3;
									((IDisposable)enumerator3).Dispose();
								}
								object o0OO.oo.2 = imserver.o0OO.oo.;
								lock (o0OO.oo.2)
								{
									try
									{
										foreach (string key2 in list3)
										{
											imserver.o0OO.oo..Remove(key2);
										}
									}
									finally
									{
										List<string>.Enumerator enumerator4;
										((IDisposable)enumerator4).Dispose();
									}
								}
								list3.Clear();
								object o0oO0.0O_oO. = imserver.o0oO0.0O_oO.;
								lock (o0oO0.0O_oO.)
								{
									try
									{
										foreach (OoO ooO in imserver.o0oO0.0O_oO..Values)
										{
											if (ooO.oooo0__.o.())
											{
												list3.Add(ooO.O_OO0.0.());
											}
										}
									}
									finally
									{
										Dictionary<string, OoO>.ValueCollection.Enumerator enumerator5;
										((IDisposable)enumerator5).Dispose();
									}
								}
								try
								{
									foreach (string key3 in list3)
									{
										OoO ooO2 = imserver.o0oO0.0O_oO.[key3];
										if (ooO2.oooo0__.o.() == SendTypeEnum.AutoFile)
										{
											AfterReceiveFileEventArgs afterReceiveFileEventArgs = new AfterReceiveFileEventArgs(ooO2.oooo0__.o.(), ooO2.OO_._0o_Oo0., ooO2.O_OO0.0.());
											O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_AfterReveiveFile", new object[]
											{
												afterReceiveFileEventArgs
											}, true, "项目", false);
										}
									}
								}
								finally
								{
									List<string>.Enumerator enumerator6;
									((IDisposable)enumerator6).Dispose();
								}
								object o0oO0.0O_oO.2 = imserver.o0oO0.0O_oO.;
								lock (o0oO0.0O_oO.2)
								{
									try
									{
										foreach (string key4 in list3)
										{
											imserver.o0oO0.0O_oO..Remove(key4);
										}
									}
									finally
									{
										List<string>.Enumerator enumerator7;
										((IDisposable)enumerator7).Dispose();
									}
								}
								list3.Clear();
							}
						}
					}
					finally
					{
						Dictionary<string, IMServer>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				if (OO_00oOO.IMClients.Count > 0)
				{
					try
					{
						foreach (IMClient imclient in OO_00oOO.IMClients.Values)
						{
							if (!imclient.O0o0_0oO._.)
							{
								if (imclient.O.Oo0OO00..Count > 0)
								{
									flag = true;
									list.Add(imclient);
								}
								List<string> list4 = new List<string>();
								if (imclient.O.Oo0OO00..Count > 0)
								{
									try
									{
										foreach (string text in imclient.O.Oo0OO00..Keys)
										{
											if ((imclient.O.Oo0OO00.[text] - DateTime.Now).TotalSeconds > 30.0)
											{
												list4.Add(text);
											}
										}
									}
									finally
									{
										Dictionary<string, DateTime>.KeyCollection.Enumerator enumerator9;
										((IDisposable)enumerator9).Dispose();
									}
								}
								try
								{
									foreach (string key5 in list4)
									{
										imclient.O.Oo0OO00..Remove(key5);
									}
								}
								finally
								{
									List<string>.Enumerator enumerator10;
									((IDisposable)enumerator10).Dispose();
								}
								list4.Clear();
								object ooooO._o0_. = imclient.OOooO._o0_.;
								lock (ooooO._o0_.)
								{
									try
									{
										foreach (o000_Oo o000_Oo3 in imclient.OOooO._o0_..Values)
										{
											if (o000_Oo3.o__.o_O_.())
											{
												list4.Add(o000_Oo3.o0o_.__0_O.());
												if (o000_Oo3.o._o00_. != null && o000_Oo3.o._o00_..FindForm() != null)
												{
													((O\u3002\u3002\u3002)o000_Oo3.o._o00_..FindForm()).oo__0.0O_Oo_0.(o000_Oo3.o._o00_.);
													o000_Oo3.o._o00_. = null;
												}
												if (o000_Oo3.o__.o_O_.() == SendTypeEnum.AutoFile)
												{
													string a_ = "";
													if (o000_Oo3.o__.o_O_.() != null)
													{
														a_ = o000_Oo3.o__.o_O_.().Name;
													}
													AfterSendFileEventArgs afterSendFileEventArgs2 = new AfterSendFileEventArgs(a_, o000_Oo3.OoO.0_o__O_o_o., o000_Oo3.oOOooo.0O_O_.());
													afterSendFileEventArgs2.ServerFileName = o000_Oo3.o__.o_O_.();
													O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_AfterSendFile", new object[]
													{
														afterSendFileEventArgs2
													}, true, "项目", false);
												}
												if ((o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile || (o000_Oo3.o__.o_O_.() != null && o000_Oo3.o__.o_O_.().FromWeChat)) && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
												{
													OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
												}
												if (o000_Oo3.oOOooo.0O_O_.())
												{
													if (Operators.CompareString(o000_Oo3.o__.o_O_.(), "", true) > 0)
													{
														if (o000_Oo3.o__.o_O_.() == SendTypeEnum.Capture || o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile || (o000_Oo3.o__.o_O_.() != null && o000_Oo3.o__.o_O_.().FromWeChat))
														{
															string text2 = "";
															if (o000_Oo3.o__.o_O_.() is OOO_0)
															{
																if (o000_Oo3.o__.o_O_.() == SendTypeEnum.Capture)
																{
																	text2 = "\u0002=?" + o000_Oo3.o__.o_O_.() + "?=";
																}
																else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
																{
																	text2 = string.Concat(new string[]
																	{
																		"\u0002<?",
																		o000_Oo3.o__.o_O_.(),
																		"\t",
																		o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
																		"?>"
																	});
																}
																imclient.O.oooO___OO.(((OOO_0)o000_Oo3.o__.o_O_.()).o0.o_O_Oo_00o_.(), text2, false);
															}
															else if (o000_Oo3.o__.o_O_.() is oOO_O)
															{
																if (o000_Oo3.o__.o_O_.() == SendTypeEnum.Capture)
																{
																	text2 = "\u0002=?" + o000_Oo3.o__.o_O_.() + "?=";
																}
																else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
																{
																	text2 = string.Concat(new string[]
																	{
																		"\u0002<?",
																		o000_Oo3.o__.o_O_.(),
																		"\t",
																		o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
																		"?>"
																	});
																}
																imclient.O.oooO___OO.(((oOO_O)o000_Oo3.o__.o_O_.()).o00o0_O_.____.(), text2, false);
															}
															else if (o000_Oo3.o__.o_O_.().FromWeChat)
															{
																if (o000_Oo3.o__.o_O_.() == SendTypeEnum.Capture)
																{
																	text2 = "={\u0002=?" + o000_Oo3.o__.o_O_.() + "?=}=";
																}
																else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
																{
																	text2 = "={\u0002<?" + o000_Oo3.o__.o_O_.() + "?>}=";
																}
																else
																{
																	text2 = "\u0002<?" + o000_Oo3.o__.o_O_.() + "?>";
																}
																imclient.Send(o000_Oo3.o__.o_O_.().Name, text2, true, false);
															}
															else
															{
																if (o000_Oo3.o__.o_O_.() == SendTypeEnum.Capture)
																{
																	text2 = "={\u0002=?" + o000_Oo3.o__.o_O_.() + "?=}=";
																}
																else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
																{
																	text2 = string.Concat(new string[]
																	{
																		"={\u0002<?",
																		o000_Oo3.o__.o_O_.(),
																		"\t",
																		o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
																		"?>}="
																	});
																}
																if (o000_Oo3.o__.o_O_.().OnLine)
																{
																	imclient.Send(o000_Oo3.o__.o_O_.().Name, text2, true, false);
																}
																imclient.Send(o000_Oo3.o__.o_O_.().Name, text2, true, true);
															}
															if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
															{
																if (o000_Oo3.o__.o_O_.() is OOO_0 || o000_Oo3.o__.o_O_.() is oOO_O)
																{
																	string a_2 = string.Concat(new string[]
																	{
																		"\u0002[我方成功上传文件\"",
																		OO_00oOO.FileSys.GetName(o000_Oo3.OoO.0_o__O_o_o.),
																		"\"(",
																		o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
																		")]\u0002"
																	});
																	imclient.O.oooO___OO.(o0000O___0.OO0_.0_.(o000_Oo3.o__.o_O_.()), a_2, 2, 1, imclient.UserName);
																	if (o000_Oo3.o__.o_O_.() is OOO_0)
																	{
																		imclient.O.oooO___OO.(((OOO_0)o000_Oo3.o__.o_O_.()).o0.o_O_Oo_00o_.(), text2, 2, 1, imclient.UserName);
																	}
																	else if (o000_Oo3.o__.o_O_.() is oOO_O)
																	{
																		imclient.O.oooO___OO.(((oOO_O)o000_Oo3.o__.o_O_.()).o00o0_O_.____.(), text2, 2, 1, imclient.UserName);
																	}
																}
																else
																{
																	string a_3 = string.Concat(new string[]
																	{
																		"\u0002[我方成功离线发送文件\"",
																		OO_00oOO.FileSys.GetName(o000_Oo3.OoO.0_o__O_o_o.),
																		"\"(",
																		o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
																		")]\u0002"
																	});
																	imclient.O.oooO___OO.(o0000O___0.OO0_.0_.(o000_Oo3.o__.o_O_.()), a_3, 2, 1, null);
																}
															}
														}
													}
													else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile)
													{
														string a_4 = string.Concat(new string[]
														{
															"\u0002[我方成功发送文件\"",
															OO_00oOO.FileSys.GetName(o000_Oo3.OoO.0_o__O_o_o.),
															"\"(",
															o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
															")]\u0002"
														});
														imclient.O.oooO___OO.(o0000O___0.OO0_.0_.(o000_Oo3.o__.o_O_.()), a_4, 2, 1, null);
													}
												}
												else if (o000_Oo3.o__.o_O_.() == SendTypeEnum.ManualFile && o000_Oo3.O0Oo000.__.)
												{
													string a_5 = string.Concat(new string[]
													{
														"\u0002{因网络问题，文件发送失败\"",
														OO_00oOO.FileSys.GetName(o000_Oo3.OoO.0_o__O_o_o.),
														"\"(",
														o0000O___0.OO0_.0_.(o000_Oo3.oOO._o_0.),
														")}\u0002"
													});
													imclient.O.oooO___OO.(o0000O___0.OO0_.0_.(o000_Oo3.o__.o_O_.()), a_5, 2, 1, null);
												}
											}
										}
									}
									finally
									{
										Dictionary<string, o000_Oo>.ValueCollection.Enumerator enumerator11;
										((IDisposable)enumerator11).Dispose();
									}
								}
								try
								{
									foreach (string key6 in list4)
									{
										imclient.OOooO._o0_..Remove(key6);
									}
								}
								finally
								{
									List<string>.Enumerator enumerator12;
									((IDisposable)enumerator12).Dispose();
								}
								list4.Clear();
								object ooooO._o0_.2 = imclient.OOooO._o0_.;
								lock (ooooO._o0_.2)
								{
									try
									{
										foreach (OoO ooO3 in imclient.OOooO._o0_..Values)
										{
											if (ooO3.oooo0__.o.())
											{
												list4.Add(ooO3.O_OO0.0.());
												if (ooO3.O00_00O_.Oo. != null && ooO3.O00_00O_.Oo..FindForm() != null)
												{
													((O\u3002\u3002\u3002)ooO3.O00_00O_.Oo..FindForm()).oo__0.0O_Oo_0.(ooO3.O00_00O_.Oo.);
													ooO3.O00_00O_.Oo. = null;
												}
												if (ooO3.oooo0__.o.() == SendTypeEnum.AutoFile)
												{
													AfterReceiveFileEventArgs afterReceiveFileEventArgs2 = new AfterReceiveFileEventArgs(ooO3.oooo0__.o.(), ooO3.OO_._0o_Oo0., ooO3.O_OO0.0.());
													O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_AfterReveiveFile", new object[]
													{
														afterReceiveFileEventArgs2
													}, true, "项目", false);
												}
												if ((ooO3.oooo0__.o.() == SendTypeEnum.ManualFile || ooO3.oooo0__.o.() == SendTypeEnum.Capture) && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
												{
													OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
												}
												if (ooO3.oooo0__.o.() == SendTypeEnum.Capture)
												{
													string text3;
													string text4;
													if (ooO3.O_OO0.0.())
													{
														text3 = ooO3.OO_._0o_Oo0.;
														text4 = ooO3.OO_._0o_Oo0..Substring((OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\").Length);
														text4 = "\u0002=(" + text4 + ")=";
													}
													else
													{
														text3 = "fail.png";
														text4 = "\u0002=(fail.png)=";
													}
													if (ooO3.oooo0__.o.() == null)
													{
														imclient.O.oooO___OO.(ooO3.oooo0__.o.(), text4, 1, 0, null);
													}
													else
													{
														if (ooO3.oooo0__.o.().RowState == DataRowState.Detached)
														{
															new OleDbCommand("Update  [Messages]  set [Content] = '" + text4 + "' Where [_Identify] = " + ooO3.oooo0__.o.()["_Identify"].ToString(), imclient.OoO.000O0o.).ExecuteNonQuery();
														}
														else
														{
															ooO3.oooo0__.o.().RowError = null;
															ooO3.oooo0__.o.()["Content"] = text4;
															imclient.oo.O__..Update(new DataRow[]
															{
																ooO3.oooo0__.o.()
															});
														}
														if (imclient.OOooO._o0_. != null && imclient.OOooO._o0_..O__0ooo.o.)
														{
															foreach (o0oOooOO00o0 o0oOooOO00o in new o0oOooOO00o0[]
															{
																imclient.OOooO._o0_..Oo_.oOoo00_.(),
																imclient.OOooO._o0_..oO0o0o.O_0o.()
															})
															{
																if (o0oOooOO00o.Tag != null)
																{
																	Dictionary<int, int> dictionary = (Dictionary<int, int>)o0oOooOO00o.Tag;
																	int key7 = Conversions.ToInteger(ooO3.oooo0__.o.()["_Identify"]);
																	if (dictionary.ContainsKey(key7))
																	{
																		int num = dictionary[key7];
																		dictionary.Remove(key7);
																		o0oOooOO00o[num, 1] = null;
																		o0oOooOO00o.SetCellImage(num, 1, OO_00oOO.GetImage(text3));
																		o0oOooOO00o.AutoSizeRow(num);
																		o0oOooOO00o.O0oo_.O_0..Add(num, text3);
																	}
																}
															}
														}
													}
												}
												else
												{
													if (ooO3.oooo0__.o.() != null)
													{
														int item = Conversions.ToInteger(ooO3.oooo0__.o.()["_Identify"]);
														object o.ooooO0oO. = imclient.O.ooooO0oO.;
														lock (o.ooooO0oO.)
														{
															if (imclient.O.ooooO0oO..Contains(item))
															{
																imclient.O.ooooO0oO..Remove(item);
															}
														}
													}
													if (ooO3.oooo0__.o.() == SendTypeEnum.ManualFile)
													{
														if (!ooO3.O_OO0.0.())
														{
															if (ooO3.o.OO0O00o.)
															{
																if (ooO3.oooo0__.o.() == null)
																{
																	string text5 = string.Concat(new string[]
																	{
																		"\u0002{因网络问题，文件接收失败\"",
																		OO_00oOO.FileSys.GetName(ooO3.OO_._0o_Oo0.),
																		"\"(",
																		o0000O___0.OO0_.0_.(ooO3.OoOo.O.),
																		")}\u0002"
																	});
																	imclient.O.oooO___OO.(ooO3.oooo0__.o.(), text5, 2, 1, null);
																}
																else
																{
																	string text5 = ooO3.oooo0__.o.()["Content"].ToString();
																	text5 = text5.Substring(3, text5.Length - 5);
																	string[] array2 = text5.Split(new char[]
																	{
																		'\t'
																	});
																	text5 = string.Concat(new string[]
																	{
																		"\u0002<?",
																		array2[0],
																		"\t",
																		array2[1],
																		"\t",
																		Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
																		"?>"
																	});
																	ooO3.oooo0__.o.()["Content"] = text5;
																	imclient.oo.O__..Update(new DataRow[]
																	{
																		ooO3.oooo0__.o.()
																	});
																}
															}
														}
														else if (ooO3.oooo0__.o.() == null)
														{
															string text6 = "\u0002[我方成功接收文件]\u0002";
															imclient.O.oooO___OO.(ooO3.oooo0__.o.(), text6, 2, 1, null);
															text6 = ooO3.OO_._0o_Oo0..Substring((OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\").Length) + "\t" + o0000O___0.OO0_.0_.(ooO3.OoOo.O.);
															text6 = "\u0002<" + text6 + ">\u0002";
															imclient.O.oooO___OO.(ooO3.oooo0__.o.(), text6, 2, 0, null);
														}
														else
														{
															string text7 = string.Concat(new string[]
															{
																ooO3.OO_._0o_Oo0..Substring((OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\").Length),
																"\t",
																o0000O___0.OO0_.0_.(ooO3.OoOo.O.),
																"\t",
																Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss")
															});
															text7 = "\u0002|" + text7 + "|\u0002";
															ooO3.oooo0__.o.()["Content"] = text7;
															imclient.oo.O__..Update(new DataRow[]
															{
																ooO3.oooo0__.o.()
															});
														}
													}
													if (ooO3.oooo0__.o.() != null && imclient.OOooO._o0_. != null && imclient.OOooO._o0_..O__0ooo.o.)
													{
														foreach (o0oOooOO00o0 o0oOooOO00o2 in new o0oOooOO00o0[]
														{
															imclient.OOooO._o0_..Oo_.oOoo00_.(),
															imclient.OOooO._o0_..oO0o0o.O_0o.()
														})
														{
															try
															{
																foreach (int num2 in o0oOooOO00o2.Ooo.0..Keys)
																{
																	if (Conversions.ToInteger(o0oOooOO00o2.Ooo.0.[num2]["_Identify"]) == Conversions.ToInteger(ooO3.oooo0__.o.()["_Identify"]))
																	{
																		if (o0oOooOO00o2.Ooo.0.[num2] != ooO3.oooo0__.o.())
																		{
																			o0oOooOO00o2.Ooo.0.[num2]["Content"] = RuntimeHelpers.GetObjectValue(ooO3.oooo0__.o.()["Content"]);
																		}
																		string text8 = ooO3.oooo0__.o.()["Content"].ToString();
																		if (ooO3.O_OO0.0.())
																		{
																			text8 = text8.Substring(2, text8.Length - 4);
																		}
																		else
																		{
																			text8 = text8.Substring(3, text8.Length - 5);
																		}
																		string[] array4 = text8.Split(new char[]
																		{
																			'\t'
																		});
																		text8 = array4[0] + "\r\n" + OO_00oOO.FileSys.GetName(array4[1]);
																		if (array4.Length == 3)
																		{
																			if (ooO3.O_OO0.0.())
																			{
																				text8 = text8 + "\r\n" + Strings.Format(Conversions.ToDate(array4[2]), "yyyy年MM月dd日 HH:mm:ss") + "下载成功!";
																			}
																			else
																			{
																				text8 = text8 + "\r\n" + Strings.Format(Conversions.ToDate(array4[2]), "yyyy年MM月dd日 HH:mm:ss") + "下载失败!";
																			}
																		}
																		o0oOooOO00o2[num2, 1] = text8;
																		o0oOooOO00o2.AutoSizeRow(num2);
																		if (ooO3.O_OO0.0.())
																		{
																			if (!o0oOooOO00o2.O0oo_.O_0..ContainsKey(num2))
																			{
																				o0oOooOO00o2.O0oo_.O_0..Add(num2, ooO3.oooo0__.o.());
																			}
																			if (o0oOooOO00o2.Ooo.0..ContainsKey(num2))
																			{
																				o0oOooOO00o2.Ooo.0..Remove(num2);
																			}
																		}
																		if (!imclient.OOooO._o0_..O0._0O0__O.().Visible || imclient.OOooO._o0_..O0._0O0__O.().Parent != o0oOooOO00o2 || Conversions.ToInteger(imclient.OOooO._o0_..O0._0O0__O.().Tag) != num2)
																		{
																			break;
																		}
																		if (ooO3.O_OO0.0.())
																		{
																			imclient.OOooO._o0_..O0._0O0__O.().Visible = false;
																			int x = o0oOooOO00o2.Width - imclient.OOooO._o0_..ooOOO_O__O._.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o2.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
																			int y = o0oOooOO00o2.Rows[num2].Bottom - imclient.OOooO._o0_..ooOOO_O__O._.().Height + o0oOooOO00o2.ScrollPosition.Y;
																			imclient.OOooO._o0_..ooOOO_O__O._.().Visible = true;
																			imclient.OOooO._o0_..ooOOO_O__O._.().Location = new Point(x, y);
																			imclient.OOooO._o0_..ooOOO_O__O._.().Tag = num2;
																			imclient.OOooO._o0_..ooOOO_O__O._.().Anchor = AnchorStyles.Right;
																			o0oOooOO00o2.Controls.Add(imclient.OOooO._o0_..ooOOO_O__O._.());
																			break;
																		}
																		imclient.OOooO._o0_..Oooo.__00_O0O_.().Text = "下载";
																		int x2 = o0oOooOO00o2.Width - imclient.OOooO._o0_..O0._0O0__O.().Width - Conversions.ToInteger(Interaction.IIf(o0oOooOO00o2.ScrollBarsVisible == ScrollBars.Vertical, SystemInformation.VerticalScrollBarWidth, 0));
																		int y2 = o0oOooOO00o2.Rows[num2].Bottom - imclient.OOooO._o0_..O0._0O0__O.().Height + o0oOooOO00o2.ScrollPosition.Y;
																		imclient.OOooO._o0_..O0._0O0__O.().Location = new Point(x2, y2);
																		break;
																	}
																}
															}
															finally
															{
																Dictionary<int, DataRow>.KeyCollection.Enumerator enumerator14;
																((IDisposable)enumerator14).Dispose();
															}
														}
													}
												}
											}
										}
									}
									finally
									{
										Dictionary<string, OoO>.ValueCollection.Enumerator enumerator13;
										((IDisposable)enumerator13).Dispose();
									}
									try
									{
										foreach (string key8 in list4)
										{
											imclient.OOooO._o0_..Remove(key8);
										}
									}
									finally
									{
										List<string>.Enumerator enumerator15;
										((IDisposable)enumerator15).Dispose();
									}
									list4.Clear();
								}
							}
						}
					}
					finally
					{
						Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator8;
						((IDisposable)enumerator8).Dispose();
					}
				}
				if (OO_00oOO.UDPClients.Count > 0)
				{
					try
					{
						foreach (UDPClient udpclient in OO_00oOO.UDPClients.Values)
						{
							if (!udpclient.O.ooo_O. && udpclient.O.ooo_O..Count > 0)
							{
								flag = true;
								list2.Add(udpclient);
							}
						}
					}
					finally
					{
						Dictionary<string, UDPClient>.ValueCollection.Enumerator enumerator16;
						((IDisposable)enumerator16).Dispose();
					}
				}
				try
				{
					foreach (IMClient a_6 in list)
					{
						o0000O___0.O_00o._O.(a_6);
					}
				}
				finally
				{
					List<IMClient>.Enumerator enumerator17;
					((IDisposable)enumerator17).Dispose();
				}
				try
				{
					foreach (UDPClient a_7 in list2)
					{
						o0000O___0.O_00o._O.(a_7);
					}
				}
				finally
				{
					List<UDPClient>.Enumerator enumerator18;
					((IDisposable)enumerator18).Dispose();
				}
				if (!flag)
				{
					o0000O___0.O_00o._O.();
				}
			}
			catch (Exception a_8)
			{
				O0_0_O__.o0OOo__._o.(a_8, "");
			}
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x0009CCDC File Offset: 0x0009AEDC
		private static void <<EMPTY_NAME>>()
		{
			if (OO_00oOO.IMServers.Count > 0)
			{
				List<IMUser> list = new List<IMUser>();
				try
				{
					foreach (IMServer imserver in OO_00oOO.IMServers.Values)
					{
						if (!imserver.o0.o0_O. && imserver.MonitorHeartbeat)
						{
							try
							{
								foreach (IMUser imuser in imserver.Users)
								{
									if ((DateTime.Now - imuser.LastHeartbeatTime).TotalSeconds > (double)imserver.HeartbeatTimeout)
									{
										list.Add(imuser);
										Server_UserLogoutEventArgs server_UserLogoutEventArgs = new Server_UserLogoutEventArgs(imuser.Name, imserver, 3);
										O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogout", new object[]
										{
											server_UserLogoutEventArgs
										}, true, "项目", false);
									}
								}
							}
							finally
							{
								IEnumerator<IMUser> enumerator2;
								if (enumerator2 != null)
								{
									enumerator2.Dispose();
								}
							}
							try
							{
								foreach (IMUser a_ in list)
								{
									imserver.Users.oO.O00.(a_);
								}
							}
							finally
							{
								List<IMUser>.Enumerator enumerator3;
								((IDisposable)enumerator3).Dispose();
							}
							try
							{
								foreach (IMUser imuser2 in list)
								{
									string s = "!3\v" + imuser2.Name + "\v" + imuser2.oO_o0O.0__OO.;
									byte[] bytes = Encoding.Unicode.GetBytes(s);
									try
									{
										foreach (string name in imuser2.Buddies)
										{
											if (imserver.Users.Contains(name) && imserver.Users[name].Buddies.Contains(imuser2.Name))
											{
												imserver.o0OO.oo..Send(bytes, bytes.Length, imserver.Users[name].WanIP);
											}
										}
									}
									finally
									{
										List<string>.Enumerator enumerator5;
										((IDisposable)enumerator5).Dispose();
									}
								}
							}
							finally
							{
								List<IMUser>.Enumerator enumerator4;
								((IDisposable)enumerator4).Dispose();
							}
						}
					}
				}
				finally
				{
					Dictionary<string, IMServer>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			if (OO_00oOO.IMClients.Count > 0)
			{
				List<IMClient> list2 = new List<IMClient>();
				try
				{
					foreach (IMClient imclient in OO_00oOO.IMClients.Values)
					{
						if (!imclient.O0o0_0oO._. && imclient.Ready && imclient.Heartbeat)
						{
							if (!imclient.O__.0OO____. && (DateTime.Now - imclient.Oo0_o00o.o.).TotalSeconds > 2.0)
							{
								string a_2 = "=@\v" + imclient.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
								imclient.O.oooO___OO.(imclient.O0o0__0__OO._., a_2);
								imclient.O__.0OO____. = true;
							}
							if ((DateTime.Now - imclient.LastReceiveHeartbeatTime).TotalSeconds > (double)imclient.HeartbeatTimeout)
							{
								Client_LogoutEventArgs client_LogoutEventArgs = new Client_LogoutEventArgs(imclient, 3);
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Disconnected", new object[]
								{
									client_LogoutEventArgs
								}, true, "项目", false);
								list2.Add(imclient);
							}
							else if ((DateTime.Now - imclient.LastReceiveHeartbeatTime).TotalSeconds > (double)(imclient.HeartbeatInterval + 5))
							{
								if (!imclient.oO_oO0Oo.oO0o_.)
								{
									imclient.oO_oO0Oo.oO0o_. = true;
									string s2 = "#\v" + SysInfo.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
									byte[] bytes2 = Encoding.Unicode.GetBytes(s2);
									imclient.O0o0__0__OO._..Send(bytes2, bytes2.Length, imclient.O0o0__0__OO._.);
								}
							}
							else if ((DateTime.Now - imclient.LastReceiveHeartbeatTime).TotalSeconds > (double)(imclient.HeartbeatInterval + 10) && !imclient.o.0_o0_0O.)
							{
								imclient.o.0_o0_0O. = true;
								string s3 = "#\v" + SysInfo.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
								byte[] bytes3 = Encoding.Unicode.GetBytes(s3);
								imclient.O0o0__0__OO._..Send(bytes3, bytes3.Length, imclient.O0o0__0__OO._.);
							}
							try
							{
								foreach (int key in imclient.O.Oo0OO00..Keys)
								{
									if ((DateTime.Now - imclient.O.Oo0OO00.[key].O0.__o0.).TotalSeconds > 5.0)
									{
										OOo ooo = imclient.O.Oo0OO00.[key];
										imclient.O.oooO___OO.(ooo.OoO_00Oo__o.OO..Name, "\u0002/" + ooo.OoO_00Oo__o.OO. + "\\\u0002", 1, 1, null);
										imclient.O.Oo0OO00..Remove(key);
										if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
										{
											OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
											break;
										}
										break;
									}
								}
							}
							finally
							{
								Dictionary<int, OOo>.KeyCollection.Enumerator enumerator7;
								((IDisposable)enumerator7).Dispose();
							}
							try
							{
								foreach (IMBuddy imbuddy in imclient.Buddies)
								{
									if (imbuddy.OnLine)
									{
										if ((DateTime.Now - imbuddy.LastReceiveHeartbeatTime).TotalSeconds > (double)imclient.HeartbeatTimeout)
										{
											imbuddy.OoO_o__oOOo.o. = 0;
											imbuddy.ooOOo__.OO. = 0;
										}
										else if ((DateTime.Now - imbuddy.LastReceiveHeartbeatTime).TotalSeconds > (double)(imclient.HeartbeatTimeout + 5))
										{
											if (!imbuddy.ooOo.ooo.)
											{
												imbuddy.ooOo.ooo. = true;
												string s4 = "#1\v" + SysInfo.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
												byte[] bytes4 = Encoding.Unicode.GetBytes(s4);
												imclient.O0o0__0__OO._..Send(bytes4, bytes4.Length, imbuddy.WanIP);
											}
										}
										else if ((DateTime.Now - imbuddy.LastReceiveHeartbeatTime).TotalSeconds > (double)(imclient.HeartbeatTimeout + 10) && !imbuddy.OOO.__.)
										{
											imbuddy.OOO.__. = true;
											string s5 = "#1\v" + SysInfo.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
											byte[] bytes5 = Encoding.Unicode.GetBytes(s5);
											imclient.O0o0__0__OO._..Send(bytes5, bytes5.Length, imbuddy.WanIP);
										}
										if (!imbuddy.O_o000o._. && (DateTime.Now - imbuddy.ooOOo__.OO.).TotalSeconds > 10.0)
										{
											imbuddy.O_o000o._. = true;
											string s6 = "#1\v" + SysInfo.UserName + "\v" + imclient.o_o_0_oO0_.0oo.;
											byte[] bytes6 = Encoding.Unicode.GetBytes(s6);
											imclient.O0o0__0__OO._..Send(bytes6, bytes6.Length, imbuddy.WanIP);
										}
									}
								}
							}
							finally
							{
								IEnumerator<IMBuddy> enumerator8;
								if (enumerator8 != null)
								{
									enumerator8.Dispose();
								}
							}
						}
					}
				}
				finally
				{
					Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator6;
					((IDisposable)enumerator6).Dispose();
				}
				try
				{
					foreach (IMClient imclient2 in list2)
					{
						O0\u3000\u3002\u3000\u3000\u3000 o0_u3000_u3002_u3000_u3000_u = new O0\u3000\u3002\u3000\u3000\u3000(imclient2, imclient2.O0o0__0__OO._.);
						o0_u3000_u3002_u3000_u3000_u.o_oOO_0O_O.0_O.().Text = "因为心跳超时,OpenQQ失去连接。";
						imclient2.dispose();
						o0_u3000_u3002_u3000_u3000_u.Show();
					}
				}
				finally
				{
					List<IMClient>.Enumerator enumerator9;
					((IDisposable)enumerator9).Dispose();
				}
			}
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x0009D54C File Offset: 0x0009B74C
		private static void <<EMPTY_NAME>>(IMServer A_0)
		{
			O_oO_ o_oO_ = null;
			object o0OO.oo. = A_0.o0OO.oo.;
			lock (o0OO.oo.)
			{
				if (A_0.o0OO.oo..Count > 0)
				{
					o_oO_ = A_0.o0OO.oo..Dequeue();
				}
			}
			if (o_oO_ != null)
			{
				string[] array = o_oO_.OoO_oOo.00o00o.().Split(new char[]
				{
					'\v'
				});
				if (array.Length == 5 && (Operators.CompareString(array[0], "@", true) == 0 || Operators.CompareString(array[0], "@1", true) == 0))
				{
					bool flag2;
					if (!o_0_oOO__.o0.0oO0.() && A_0.Users.Count >= 20)
					{
						A_0.o0O.ooo0_0.(o_oO_.OoO_oOo.00o00o.(), o__Oo__OOO0_.DecryptText(o0000O___0.ooo__O00.0., "my", "fox"));
						flag2 = true;
					}
					if (A_0.Users.Count >= 30000)
					{
						A_0.o0O.ooo0_0.(o_oO_.OoO_oOo.00o00o.(), o__Oo__OOO0_.DecryptText("wrHFS8arXitNj8TCWH3qKdqJLP7LcUd5czaICHqnVRs5a3tbOpT8fw==", "fox", "table"));
						flag2 = true;
					}
					Server_UserLoggingEventArgs server_UserLoggingEventArgs = new Server_UserLoggingEventArgs(array[1], array[2], A_0, o_oO_, array);
					if (!flag2)
					{
						if (Operators.CompareString(array[0], "@1", true) == 0)
						{
							server_UserLoggingEventArgs.BuildIn = true;
						}
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogging", new object[]
						{
							server_UserLoggingEventArgs
						}, true, "项目", false);
					}
					if (!server_UserLoggingEventArgs.AsyncExecute)
					{
						o0000O___0.O_00o._O.(A_0, server_UserLoggingEventArgs, o_oO_, array);
					}
				}
				else
				{
					if (array.Length == 3 && Operators.CompareString(array[0], "+@", true) == 0)
					{
						if (!A_0.Users.Contains(array[1]) || Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) != 0)
						{
							goto IL_A0E;
						}
						Server_UserEventArgs server_UserEventArgs = new Server_UserEventArgs(array[1], A_0);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogged", new object[]
						{
							server_UserEventArgs
						}, true, "项目", false);
						IMUser imuser = A_0.Users[array[1]];
						try
						{
							foreach (string text in A_0.Users[array[1]].Buddies)
							{
								if (A_0.Users.Contains(text) && A_0.Users[text].Buddies.Contains(array[1]))
								{
									A_0.O0_OoO00_0.0.(text, string.Concat(new string[]
									{
										"@\v",
										array[1],
										"\v",
										A_0.Users[text].oO_o0O.0__OO.,
										"\v",
										imuser.WanIP.ToString(),
										"\v",
										imuser.oO_o0O.0__OO.,
										"\v",
										imuser.LanIPAddress
									}));
								}
							}
							goto IL_A0E;
						}
						finally
						{
							List<string>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
					}
					if (array.Length == 3 && Operators.CompareString(array[0], "-@", true) == 0)
					{
						if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) == 0)
						{
							A_0.Users.oO.O00.(array[1]);
						}
					}
					else
					{
						if (array.Length == 3 && Operators.CompareString(array[0], "=@", true) == 0)
						{
							IMUser imuser2 = A_0.Users[array[1]];
							try
							{
								foreach (string text2 in A_0.Users[array[1]].Buddies)
								{
									if (A_0.Users.Contains(text2) && A_0.Users[text2].Buddies.Contains(array[1]))
									{
										A_0.O0_OoO00_0.0.(text2, string.Concat(new string[]
										{
											"@\v",
											array[1],
											"\v",
											A_0.Users[text2].oO_o0O.0__OO.,
											"\v",
											imuser2.WanIP.ToString(),
											"\v",
											imuser2.oO_o0O.0__OO.,
											"\v",
											imuser2.LanIPAddress
										}));
									}
								}
								goto IL_A0E;
							}
							finally
							{
								List<string>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
						}
						if (array.Length == 3 && Operators.CompareString(array[0], "!1", true) == 0)
						{
							if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) == 0)
							{
								try
								{
									foreach (string text3 in A_0.Users[array[1]].Buddies)
									{
										if (A_0.Users.Contains(text3) && A_0.Users[text3].Buddies.Contains(array[1]))
										{
											A_0.O0_OoO00_0.0.(text3, o_oO_.OoO_oOo.00o00o.());
										}
									}
								}
								finally
								{
									List<string>.Enumerator enumerator3;
									((IDisposable)enumerator3).Dispose();
								}
								A_0.Users.oO.O00.(array[1]);
								Server_UserLogoutEventArgs server_UserLogoutEventArgs = new Server_UserLogoutEventArgs(array[1], A_0, 1);
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogout", new object[]
								{
									server_UserLogoutEventArgs
								}, true, "项目", false);
							}
						}
						else if (array.Length == 3 && Operators.CompareString(array[0], "^", true) == 0)
						{
							if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) == 0)
							{
								o0000O___0.O_ooo @object = new o0000O___0.O_ooo(array, A_0, o_oO_);
								new Thread(new ThreadStart(@object.ooo__O00.0.)).Start();
							}
						}
						else if (array.Length == 3 && Operators.CompareString(array[0], "+$", true) == 0)
						{
							if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) == 0)
							{
								o0000O___0.O0oo0_O_O0o object2 = new o0000O___0.O0oo0_O_O0o(A_0, array[1], o_oO_.OoO_oOo.00o00o.());
								new Thread(new ThreadStart(object2.ooo__O00.0.)).Start();
							}
						}
						else
						{
							if (array.Length == 2 && Operators.CompareString(array[0], "%5", true) == 0)
							{
								object o0OO.oo.2 = A_0.o0OO.oo.;
								lock (o0OO.oo.2)
								{
									try
									{
										foreach (o000_Oo o000_Oo in A_0.o0OO.oo..Values)
										{
											if (Operators.CompareString(o000_Oo.o0o_.__0_O.(), array[1], true) == 0)
											{
												o000_Oo.OoO.0_o__O_o_o. = true;
												break;
											}
										}
									}
									finally
									{
										Dictionary<string, o000_Oo>.ValueCollection.Enumerator enumerator4;
										((IDisposable)enumerator4).Dispose();
									}
								}
								object o0oO0.0O_oO. = A_0.o0oO0.0O_oO.;
								lock (o0oO0.0O_oO.)
								{
									try
									{
										foreach (OoO ooO in A_0.o0oO0.0O_oO..Values)
										{
											if (Operators.CompareString(ooO.O_OO0.0.(), array[1], true) == 0)
											{
												ooO.O.oo_o0. = true;
												break;
											}
										}
										goto IL_A0E;
									}
									finally
									{
										Dictionary<string, OoO>.ValueCollection.Enumerator enumerator5;
										((IDisposable)enumerator5).Dispose();
									}
								}
							}
							if (array.Length == 5 && Operators.CompareString(array[0], ".", true) == 0)
							{
								if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[2], true) == 0)
								{
									Server_ChangeUserPasswordEventArgs server_ChangeUserPasswordEventArgs = new Server_ChangeUserPasswordEventArgs(array[1], A_0, array[3], array[4], o_oO_);
									O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserChangePassword", new object[]
									{
										server_ChangeUserPasswordEventArgs
									}, true, "项目", false);
									if (Operators.CompareString(server_ChangeUserPasswordEventArgs.ReturnMessage, "", true) > 0)
									{
										A_0.o0O.ooo0_0.(o_oO_.OoO_oOo.00o00o.(), server_ChangeUserPasswordEventArgs.ReturnMessage);
									}
								}
							}
							else if (array.Length == 4 && Operators.CompareString(array[0], "$", true) == 0)
							{
								if (A_0.Users.Contains(array[1]) && Operators.CompareString(A_0.Users[array[1]].oO_o0O.0__OO., array[3], true) == 0)
								{
									Server_MessageEventargs server_MessageEventargs = new Server_MessageEventargs(A_0, array[1], array[2], o_oO_, array);
									O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_ReceivedMessage", new object[]
									{
										server_MessageEventargs
									}, true, "项目", false);
									if (!server_MessageEventargs.AsyncExecute && Operators.CompareString(server_MessageEventargs.ReturnValue, "", true) > 0)
									{
										string a_ = "$\v\v" + server_MessageEventargs.ReturnValue + "\v" + array[3];
										A_0.o0O.ooo0_0.(o_oO_.OoO_oOo.00o00o.(), a_);
									}
								}
							}
							else if (array.Length == 5 && Operators.CompareString(array[0], "=$", true) == 0 && A_0.Users.Contains(array[2]) && Operators.CompareString(A_0.Users[array[2]].oO_o0O.0__OO., array[4], true) == 0)
							{
								array[1].Trim(new char[]
								{
									'"'
								});
								bool a_2;
								if (array[3].StartsWith("={") && array[3].EndsWith("}="))
								{
									a_2 = true;
									array[3] = array[3].Substring(2, array[3].Length - 4);
								}
								int a_3;
								if (array[3].StartsWith("\u0002=?") && array[3].EndsWith("?="))
								{
									a_3 = 1;
									array[3] = array[3].Substring(3, array[3].Length - 5);
								}
								else if (array[3].StartsWith("\u0002<?") && array[3].EndsWith("?>"))
								{
									a_3 = 2;
									array[3] = array[3].Substring(3, array[3].Length - 5);
								}
								WeChatMessageReceived weChatMessageReceived = new WeChatMessageReceived(A_0, array[2], array[1], array[3], a_3, a_2);
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_WeMessageReceived", new object[]
								{
									weChatMessageReceived
								}, true, "项目", false);
							}
						}
					}
				}
				IL_A0E:
				if (A_0.o0OO.oo..Count > 0)
				{
					o0000O___0.O_00o._O.(A_0);
				}
			}
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x0009DFE0 File Offset: 0x0009C1E0
		internal static void <<EMPTY_NAME>>(IMServer A_0, Server_UserLoggingEventArgs A_1, O_oO_ A_2, string[] A_3)
		{
			if (A_1.Success)
			{
				if (A_1.Buddies.Count > 500)
				{
					A_0.o0O.ooo0_0.(A_2.OoO_oOo.00o00o.(), o__Oo__OOO0_.DecryptText("sIAeellQZKFEKq5D6slLtIZlvAuH2x6+wZg3O0lan8E=", "fox", "table"));
					return;
				}
				if (A_0.Users.Contains(A_3[1]))
				{
					A_0.O0_OoO00_0.0.(A_3[1], "&2\v" + A_3[1] + "\v" + A_0.Users[A_3[1]].oO_o0O.0__OO.);
					Server_UserLogoutEventArgs server_UserLogoutEventArgs = new Server_UserLogoutEventArgs(A_3[1], A_0, 4);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogout", new object[]
					{
						server_UserLogoutEventArgs
					}, true, "项目", false);
					A_0.Users.oO.O00.(A_3[1]);
				}
				A_0.Users.O__.__O_0Ooo_.(new IMUser(A_3[1], A_2.OoO_oOo.00o00o.()));
				A_0.Users[A_3[1]].oO_o0O.0__OO. = A_3[3];
				A_0.Users[A_3[1]].Buddies.AddRange(A_1.Buddies);
				if (Operators.CompareString(A_3[4], "None", true) != 0)
				{
					A_0.Users[A_3[1]].LanIP = o0000O___0.O_00o._O.(A_3[4]);
				}
				A_0.o0O.ooo0_0.(A_2.OoO_oOo.00o00o.(), string.Concat(new string[]
				{
					A_3[1],
					"\v",
					A_1.Message,
					"\v",
					Interaction.IIf(A_0.MonitorHeartbeat, 1, 0).ToString(),
					"\v",
					Conversions.ToString(A_0.HeartbeatInterval),
					"\v",
					Conversions.ToString(A_0.HeartbeatTimeout),
					"\v",
					A_2.OoO_oOo.00o00o.().ToString(),
					"\v",
					Conversions.ToString(A_1.Buddies.Count)
				}));
				return;
			}
			else
			{
				if (Operators.CompareString(A_1.Message, "", true) > 0)
				{
					A_0.o0O.ooo0_0.(A_2.OoO_oOo.00o00o.(), A_1.Message);
					return;
				}
				A_0.o0O.ooo0_0.(A_2.OoO_oOo.00o00o.(), "未知错误");
				return;
			}
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x0009E20C File Offset: 0x0009C40C
		private static void <<EMPTY_NAME>>(IMClient A_0)
		{
			O_oO_ o_oO_ = null;
			object o.Oo0OO00. = A_0.O.Oo0OO00.;
			lock (o.Oo0OO00.)
			{
				if (A_0.O.Oo0OO00..Count > 0)
				{
					o_oO_ = A_0.O.Oo0OO00..Dequeue();
				}
			}
			if (o_oO_ != null)
			{
				string[] array = o_oO_.OoO_oOo.00o00o.().Split(new char[]
				{
					'\v'
				});
				if (array.Length == 6 && Operators.CompareString(array[0], "@", true) == 0 && Operators.CompareString(array[2], A_0.o_o_0_oO0_.0oo., true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]) && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[4], true) != 0 && Operators.CompareString(o_oO_.OoO_oOo.00o00o.().ToString(), A_0.O0o0__0__OO._..ToString(), true) == 0)
					{
						if (A_0.Buddies[array[1]].OnLine)
						{
							Client_BuddyLogoutEventArgs client_BuddyLogoutEventArgs = new Client_BuddyLogoutEventArgs(array[1], A_0, 4);
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_BuddyLogout", new object[]
							{
								client_BuddyLogoutEventArgs
							}, true, "项目", false);
							A_0.O_.o0_0_0oo00.(A_0.Buddies[array[1]]);
						}
						IMBuddy imbuddy = A_0.Buddies[array[1]];
						imbuddy.WanIP = o0000O___0.O_00o._O.(array[3]);
						imbuddy.RandKey = array[4];
						imbuddy.OoO_o__oOOo.o. = 0;
						imbuddy.ooOOo__.OO. = 0;
						imbuddy.LastReceiveHeartbeatTime = DateTime.Now;
						imbuddy.Ready = true;
						imbuddy.ooOo.ooo. = false;
						imbuddy.OOO.__. = false;
						imbuddy.O_o000o._. = false;
						imbuddy.ooOOo__.OO. = DateTime.Now;
						if (Operators.CompareString(array[5], "None", true) != 0)
						{
							imbuddy.LanIP = o0000O___0.O_00o._O.(array[5]);
							string text = imbuddy.WanIP.ToString();
							string text2 = A_0.WanIP.ToString();
							text = text.Substring(0, text.IndexOf(":"));
							text2 = text2.Substring(0, text2.IndexOf(":"));
							if (Operators.CompareString(text, text2, true) == 0)
							{
								A_0.O.oooO___OO.(imbuddy.LanIP, "#1\v" + A_0.UserName + "\v" + A_0.o_o_0_oO0_.0oo.);
							}
						}
						else
						{
							imbuddy.LanIP = null;
						}
						if (A_0.OOooO._o0_. != null && A_0.OOooO._o0_..O__0ooo.o.)
						{
							IMBuddy imbuddy2 = A_0.Buddies[array[1]];
							try
							{
								foreach (object obj in A_0.OOooO._o0_..oO0o0o.O_0o.().Pages)
								{
									C1TopicPage c1TopicPage = (C1TopicPage)obj;
									C1TopicLink c1TopicLink = c1TopicPage.FindLinkByTag(imbuddy2);
									if (c1TopicLink != null)
									{
										if (c1TopicLink.TopicPage.Index == 0)
										{
											c1TopicLink.ImageIndex = 0;
										}
										else
										{
											c1TopicLink.ImageIndex = 11;
										}
										int num = 0;
										int num2 = c1TopicPage.Links.Count - 1;
										for (int i = 0; i <= num2; i++)
										{
											object objectValue = RuntimeHelpers.GetObjectValue(c1TopicPage.Links[i].Tag);
											if (i != c1TopicLink.Index && (objectValue is OOO_0 || objectValue is oOO_O || ((IMBuddy)objectValue).OnLine))
											{
												num++;
											}
										}
										num = Math.Min(num, c1TopicPage.Links.Count - 1);
										if (num != c1TopicLink.Index)
										{
											c1TopicPage.Links.Remove(c1TopicLink);
											c1TopicPage.Links.Insert(num, c1TopicLink);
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
							if (A_0.OOooO._o0_..o0O_oO_OO0O.o. != null && A_0.OOooO._o0_..o0O_oO_OO0O.o..Tag == imbuddy2)
							{
								A_0.OOooO._o0_..o_0.O_O0.("对方已经上线!");
							}
						}
						A_0.O.oooO___OO.(array[1], "#\v" + A_0.UserName + "\v" + A_0.o_o_0_oO0_.0oo.);
						Client_BuddyLoginEventArgs client_BuddyLoginEventArgs = new Client_BuddyLoginEventArgs(array[1], A_0);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_BuddyLogin", new object[]
						{
							client_BuddyLoginEventArgs
						}, true, "项目", false);
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "!1", true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]) && A_0.Buddies[array[1]].OnLine && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[2], true) == 0)
					{
						A_0.O_.o0_0_0oo00.(A_0.Buddies[array[1]]);
						Client_BuddyLogoutEventArgs client_BuddyLogoutEventArgs2 = new Client_BuddyLogoutEventArgs(array[1], A_0, 1);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_BuddyLogout", new object[]
						{
							client_BuddyLogoutEventArgs2
						}, true, "项目", false);
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "!2", true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]) && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[2], true) == 0)
					{
						A_0.O_.o0_0_0oo00.(A_0.Buddies[array[1]]);
						Client_BuddyLogoutEventArgs client_BuddyLogoutEventArgs3 = new Client_BuddyLogoutEventArgs(array[1], A_0, 2);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_BuddyLogout", new object[]
						{
							client_BuddyLogoutEventArgs3
						}, true, "项目", false);
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "!3", true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]) && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[2], true) == 0)
					{
						A_0.O_.o0_0_0oo00.(A_0.Buddies[array[1]]);
						Client_BuddyLogoutEventArgs client_BuddyLogoutEventArgs4 = new Client_BuddyLogoutEventArgs(array[1], A_0, 3);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_BuddyLogout", new object[]
						{
							client_BuddyLogoutEventArgs4
						}, true, "项目", false);
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "&1", true) == 0)
				{
					if (Operators.CompareString(A_0.UserName, array[1], true) == 0 && Operators.CompareString(A_0.o_o_0_oO0_.0oo., array[2], true) == 0)
					{
						Client_LogoutEventArgs client_LogoutEventArgs = new Client_LogoutEventArgs(A_0, 2);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Disconnected", new object[]
						{
							client_LogoutEventArgs
						}, true, "项目", false);
						A_0.dispose();
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "&2", true) == 0)
				{
					if (Operators.CompareString(A_0.UserName, array[1], true) == 0 && Operators.CompareString(A_0.o_o_0_oO0_.0oo., array[2], true) == 0)
					{
						Client_LogoutEventArgs client_LogoutEventArgs2 = new Client_LogoutEventArgs(A_0, 4);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Disconnected", new object[]
						{
							client_LogoutEventArgs2
						}, true, "项目", false);
						A_0.dispose();
					}
				}
				else if (array.Length == 3 && Operators.CompareString(array[0], "&3", true) == 0)
				{
					if (Operators.CompareString(A_0.UserName, array[1], true) == 0 && Operators.CompareString(A_0.o_o_0_oO0_.0oo., array[2], true) == 0)
					{
						Client_LogoutEventArgs client_LogoutEventArgs3 = new Client_LogoutEventArgs(A_0, 5);
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Disconnected", new object[]
						{
							client_LogoutEventArgs3
						}, true, "项目", false);
						O0\u3000\u3002\u3000\u3000\u3000 o0_u3000_u3002_u3000_u3000_u = new O0\u3000\u3002\u3000\u3000\u3000(A_0, A_0.O0o0__0__OO._.);
						o0_u3000_u3002_u3000_u3000_u.o_oOO_0O_O.0_O.().Text = "服务端QQServer关闭,OpenQQ失去连接。";
						A_0.dispose();
						o0_u3000_u3002_u3000_u3000_u.Show();
					}
				}
				else if (array.Length == 7 && Operators.CompareString(array[0], "*", true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]))
					{
						o0000O___0.OO0_.0_.(A_0, array[2], array[4], array[1], array[3], array[5], Conversions.ToDate(array[6]));
					}
				}
				else if (array.Length == 5 && Operators.CompareString(array[0], "*1", true) == 0)
				{
					if (A_0.oOo_o____o.o..ContainsKey(array[3]) || A_0.oOo_o____o.o..ContainsKey(array[3]))
					{
						int a_ = 0;
						f4 ooooO._o0_. = A_0.OOooO._o0_.;
						if (ooooO._o0_. != null && ooooO._o0_..Visible && ooooO._o0_..o0O_oO_OO0O.o. != null)
						{
							if (ooooO._o0_..o0O_oO_OO0O.o..Tag is OOO_0)
							{
								if (Operators.CompareString(((OOO_0)ooooO._o0_..o0O_oO_OO0O.o..Tag).o0.o_O_Oo_00o_.(), array[3], true) == 0)
								{
									a_ = 1;
								}
							}
							else if (ooooO._o0_..o0O_oO_OO0O.o..Tag is oOO_O && Operators.CompareString(((oOO_O)ooooO._o0_..o0O_oO_OO0O.o..Tag).o00o0_O_.____.(), array[3], true) == 0)
							{
								a_ = 1;
							}
						}
						string text3 = array[4];
						if (text3.StartsWith("{!}"))
						{
							text3 = text3.Substring(3);
							OO_00oOO.PopMessage(text3, array[1], PopiconEnum.Infomation, -1);
						}
						A_0.O.oooO___OO.(array[3], text3, 1, a_, array[1]);
					}
				}
				else if (array.Length == 4 && Operators.CompareString(array[0], "*2", true) == 0)
				{
					if (A_0.oOo_o____o.o..ContainsKey(array[3]) && Operators.CompareString(A_0.oOo_o____o.o.[array[3]].o0_o.00o__O.().RandKey, array[2], true) == 0)
					{
						o0000O___0.O_00o._O.(A_0, array[3]);
					}
				}
				else if (array.Length == 6 && Operators.CompareString(array[0], "*3", true) == 0)
				{
					if (A_0.oOo_o____o.o..ContainsKey(array[3]) && Operators.CompareString(A_0.oOo_o____o.o.[array[3]].o0_o.00o__O.().RandKey, array[2], true) == 0)
					{
						if (Operators.CompareString(array[4], "", true) > 0)
						{
							string a_2 = "\u0002(有新用户加入会议:\r\n" + array[4] + ")\u0002";
							A_0.O.oooO___OO.(array[3], a_2, 2, 1, array[1]);
						}
						if (Operators.CompareString(array[5], "", true) > 0)
						{
							string a_2 = "\u0002(有用户被请出会议:\r\n" + array[5] + ")\u0002";
							A_0.O.oooO___OO.(array[3], a_2, 2, 1, array[1]);
						}
					}
				}
				else if (array.Length == 6 && Operators.CompareString(array[0], "%5", true) == 0)
				{
					if (A_0.Buddies.Contains(array[1]) && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[2], true) == 0)
					{
						oO0oooOo oO0oooOo = new oO0oooOo(A_0, A_0.Buddies[array[1]], array[4], array[3]);
						oO0oooOo.O0o0._00__O0_o.().Text = OO_00oOO.FileSys.GetName(array[4]);
						oO0oooOo.oO.oo00_o0_o_.().Text = array[5];
						if (A_0.oOo_o____o.o. == null)
						{
							A_0.oOo_o____o.o. = new O\u3002\u3002\u3002(A_0);
							A_0.oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
						}
						A_0.oOo_o____o.o..ooO.0O.(oO0oooOo);
						A_0.oOo_o____o.o..Show();
						string a_3 = string.Concat(new string[]
						{
							"\u0002(对方请求发送文件\"",
							array[4],
							"\"(",
							array[5],
							"))\u0002"
						});
						A_0.O.oooO___OO.(array[1], a_3, 2, 1, null);
						if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
						{
							OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
						}
					}
				}
				else
				{
					if (array.Length == 2 && Operators.CompareString(array[0], "%5", true) == 0)
					{
						if (A_0.oOo_o____o.o. == null || A_0.oOo_o____o.o..IsDisposed)
						{
							goto IL_15F9;
						}
						try
						{
							foreach (object obj2 in A_0.oOo_o____o.o..Controls)
							{
								Control control = (Control)obj2;
								if (control is O_o && Operators.CompareString(((O_o)control).o0.O__oO_., array[1], true) == 0)
								{
									A_0.oOo_o____o.o..oo__0.0O_Oo_0.(control);
									object ooooO._o0_.2 = A_0.OOooO._o0_.;
									bool flag3;
									lock (ooooO._o0_.2)
									{
										try
										{
											foreach (o000_Oo o000_Oo in A_0.OOooO._o0_..Values)
											{
												if (Operators.CompareString(o000_Oo.o0o_.__0_O.(), array[1], true) == 0)
												{
													o000_Oo.OoO.0_o__O_o_o. = true;
													flag3 = true;
													break;
												}
											}
										}
										finally
										{
											Dictionary<string, o000_Oo>.ValueCollection.Enumerator enumerator3;
											((IDisposable)enumerator3).Dispose();
										}
									}
									string name = OO_00oOO.FileSys.GetName(((O_o)control).O_o_o.0Ooo.);
									string a_4 = string.Concat(new string[]
									{
										"\u0002{对方",
										Interaction.IIf(!flag3, "拒绝", "取消").ToString(),
										"接收文件\"",
										OO_00oOO.FileSys.GetName(name),
										"\"}\u0002"
									});
									A_0.O.oooO___OO.(((O_o)control).O_o_o.0Ooo..Name, a_4, 2, 1, null);
									if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
									{
										OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
									}
								}
								if (control is oO0oooOo && Operators.CompareString(((oO0oooOo)control).o0o_.__0_O., array[1], true) == 0)
								{
									A_0.oOo_o____o.o..oo__0.0O_Oo_0.(control);
									object ooooO._o0_.3 = A_0.OOooO._o0_.;
									lock (ooooO._o0_.3)
									{
										try
										{
											foreach (OoO ooO in A_0.OOooO._o0_..Values)
											{
												if (Operators.CompareString(ooO.O_OO0.0.(), array[1], true) == 0)
												{
													ooO.O.oo_o0. = true;
													break;
												}
											}
										}
										finally
										{
											Dictionary<string, OoO>.ValueCollection.Enumerator enumerator4;
											((IDisposable)enumerator4).Dispose();
										}
									}
									string name2 = OO_00oOO.FileSys.GetName(((oO0oooOo)control).o__.o_O_.);
									string a_5 = "\u0002{对方取消发送文件\"" + OO_00oOO.FileSys.GetName(name2) + "\"}\u0002";
									A_0.O.oooO___OO.(((oO0oooOo)control).O0_.o0_OO_o..Name, a_5, 2, 1, null);
								}
							}
							goto IL_15F9;
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
					}
					if (array.Length == 2 && Operators.CompareString(array[0], "%6", true) == 0)
					{
						if (A_0.oOo_o____o.o. == null || A_0.oOo_o____o.o..IsDisposed)
						{
							goto IL_15F9;
						}
						try
						{
							foreach (object obj3 in A_0.oOo_o____o.o..Controls)
							{
								Control control2 = (Control)obj3;
								if (control2 is O_o)
								{
									O_o o_o = (O_o)control2;
									if (Operators.CompareString(o_o.o0.O__oO_., array[1], true) == 0 && !o_o.O_o_o.0Ooo.)
									{
										o_o.O_o_o.0Ooo. = true;
										o_o.oo_o0__.o_.().Visible = false;
										o_o.OoO0O__.0o__0O.();
										string a_6 = "\u0002(我方开始发送文件\"" + OO_00oOO.FileSys.GetName(o_o.O_o_o.0Ooo.) + "\")\u0002";
										A_0.O.oooO___OO.(o_o.O_o_o.0Ooo..Name, a_6, 2, 1, null);
									}
								}
							}
							goto IL_15F9;
						}
						finally
						{
							IEnumerator enumerator5;
							if (enumerator5 is IDisposable)
							{
								(enumerator5 as IDisposable).Dispose();
							}
						}
					}
					if (array.Length == 2 && Operators.CompareString(array[0], "%7", true) == 0)
					{
						if (A_0.oOo_o____o.o. == null || A_0.oOo_o____o.o..IsDisposed)
						{
							goto IL_15F9;
						}
						try
						{
							foreach (object obj4 in A_0.oOo_o____o.o..Controls)
							{
								Control control3 = (Control)obj4;
								if (control3 is oO0oooOo && Operators.CompareString(((oO0oooOo)control3).o0o_.__0_O., array[1], true) == 0)
								{
									A_0.oOo_o____o.o..oo__0.0O_Oo_0.(control3);
									object ooooO._o0_.4 = A_0.OOooO._o0_.;
									lock (ooooO._o0_.4)
									{
										try
										{
											foreach (OoO ooO2 in A_0.OOooO._o0_..Values)
											{
												if (Operators.CompareString(ooO2.O_OO0.0.(), array[1], true) == 0)
												{
													ooO2.O.oo_o0. = true;
													break;
												}
											}
										}
										finally
										{
											Dictionary<string, OoO>.ValueCollection.Enumerator enumerator7;
											((IDisposable)enumerator7).Dispose();
										}
									}
									string name3 = OO_00oOO.FileSys.GetName(((oO0oooOo)control3).o__.o_O_.);
									string a_7 = "\u0002(对方选择离线发送文件\"" + OO_00oOO.FileSys.GetName(name3) + "\")\u0002";
									A_0.O.oooO___OO.(((oO0oooOo)control3).O0_.o0_OO_o..Name, a_7, 2, 1, null);
								}
							}
							goto IL_15F9;
						}
						finally
						{
							IEnumerator enumerator6;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
					if (array.Length == 3 && Operators.CompareString(array[0], "=$", true) == 0)
					{
						if (Operators.CompareString(o_oO_.OoO_oOo.00o00o.().ToString(), A_0.O0o0__0__OO._..ToString(), true) == 0)
						{
							string text4 = array[2];
							if (text4.StartsWith("={") && text4.EndsWith("}="))
							{
								text4 = text4.Substring(2, text4.Length - 4);
								string[] array2 = array[1].Split(new char[]
								{
									'\t'
								});
								if (A_0.Buddies.Contains(array2[0]))
								{
									A_0.O.oooO___OO.(array2[0], text4, 1, 0, null);
								}
								else if (array2.Length == 2)
								{
									A_0.AddWeChatUser(array2[0], array2[1]);
									A_0.O.oooO___OO.(array2[0], text4, 1, 0, null);
								}
							}
							else
							{
								int a_8;
								if (text4.StartsWith("\u0002=?") && text4.EndsWith("?="))
								{
									a_8 = 1;
								}
								else if (text4.StartsWith("\u0002<?") && text4.EndsWith("?>"))
								{
									a_8 = 2;
								}
								weMessageReceived weMessageReceived = new weMessageReceived(A_0, array[1], a_8, array[2]);
								O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_WeMessageReceived", new object[]
								{
									weMessageReceived
								}, true, "项目", false);
							}
						}
					}
					else if (array.Length == 4 && Operators.CompareString(array[0], "$", true) == 0 && ((Operators.CompareString(array[1], "", true) == 0 && Operators.CompareString(A_0.o_o_0_oO0_.0oo., array[3], true) == 0) || (Operators.CompareString(array[1], "[System]", true) == 0 && Operators.CompareString(o_oO_.OoO_oOo.00o00o.().ToString(), A_0.O0o0__0__OO._..ToString(), true) == 0) || (A_0.Buddies.Contains(array[1]) && Operators.CompareString(A_0.Buddies[array[1]].RandKey, array[3], true) == 0)))
					{
						if (Operators.CompareString(array[1], "", true) > 0 && array[2].StartsWith("\u0003") && array[2].EndsWith("\u0003"))
						{
							string text5 = array[2];
							text5 = text5.Substring(1, text5.Length - 2);
							int key;
							if (int.TryParse(text5, out key) && A_0.O.Oo0OO00..ContainsKey(key))
							{
								A_0.O.Oo0OO00..Remove(key);
							}
						}
						else if (array[2].StartsWith("={") && array[2].EndsWith("}="))
						{
							int a_9 = 0;
							if (A_0.OOooO._o0_. != null)
							{
								f4 ooooO._o0_.5 = A_0.OOooO._o0_.;
								if (ooooO._o0_.5.o0O_oO_OO0O.o. != null && ooooO._o0_.5.o0O_oO_OO0O.o..Tag is IMBuddy && Operators.CompareString(((IMBuddy)ooooO._o0_.5.o0O_oO_OO0O.o..Tag).Name, array[1], true) == 0)
								{
									a_9 = 1;
								}
							}
							string text6 = array[2].Substring(2, array[2].Length - 4);
							if (Operators.CompareString(array[1], "", true) > 0 && text6.IndexOf('\u0004') > 0)
							{
								string[] array3 = text6.Split(new char[]
								{
									'\u0004'
								});
								text6 = array3[0];
								int num3;
								if (int.TryParse(array3[1], out num3))
								{
									string msg = "\u0003" + num3.ToString() + "\u0003";
									A_0.Send(array[1], msg, true, false);
								}
							}
							if (Operators.CompareString(text6, "", true) > 0 && ((text6.StartsWith("\u0002<?") && text6.EndsWith("?>")) || (text6.StartsWith("\u0002=?") && text6.EndsWith("?="))))
							{
								if (!A_0.O.Oo0OO00..ContainsKey(text6.ToLower()) || (A_0.O.Oo0OO00.[text6.ToLower()] - DateTime.Now).TotalSeconds > 10.0)
								{
									A_0.O.oooO___OO.(array[1], text6, 1, a_9, null);
									A_0.O.Oo0OO00..Add(text6.ToLower(), DateTime.Now);
								}
							}
							else if (Operators.CompareString(text6, "", true) > 0 && text6.StartsWith("\u0002\u0002<?") && text6.EndsWith("?>"))
							{
								text6 = text6.Substring(1);
								A_0.O.oooO___OO.(array[1], text6, 1, a_9, null);
							}
							else if (Operators.CompareString(text6, "", true) > 0 && text6.StartsWith("\u0002\u0002=?") && text6.EndsWith("?="))
							{
								text6 = text6.Substring(1);
								A_0.O.oooO___OO.(array[1], text6, 1, a_9, null);
							}
							else
							{
								if (text6.StartsWith("{!}"))
								{
									text6 = text6.Substring(3);
									string text7 = array[1];
									if (Operators.CompareString(text7, "[System]", true) == 0)
									{
										text7 = "系统通知";
									}
									OO_00oOO.PopMessage(text6, text7, PopiconEnum.Infomation, -1);
								}
								A_0.O.oooO___OO.(array[1], text6, 1, a_9, null);
							}
						}
						else
						{
							Client_MessageEventargs client_MessageEventargs = new Client_MessageEventargs(A_0, array[1], array[2]);
							client_MessageEventargs.SendTime = DateTime.Now;
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_ReceivedMessage", new object[]
							{
								client_MessageEventargs
							}, true, "项目", false);
						}
					}
				}
				IL_15F9:
				if (A_0.O.Oo0OO00..Count > 0)
				{
					o0000O___0.O_00o._O.(A_0);
				}
			}
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0009F934 File Offset: 0x0009DB34
		private static void <<EMPTY_NAME>>(IMClient A_0, string A_1, string A_2, string A_3, string A_4, string A_5, DateTime A_6)
		{
			try
			{
				oOO_O oOO_O = new oOO_O(A_1, A_2, A_0.Buddies[A_3], A_4, A_5);
				oOO_O.o0_o.00o__O.(A_6);
				A_0.oOo_o____o.o..Add(A_2, oOO_O);
				if (A_0.OOooO._o0_. != null && A_0.OOooO._o0_..O__0ooo.o.)
				{
					C1TopicLink c1TopicLink = new C1TopicLink();
					c1TopicLink.Text = A_1;
					c1TopicLink.Tag = oOO_O;
					c1TopicLink.ImageIndex = 9;
					A_0.OOooO._o0_..oO0o0o.O_0o.().Pages[0].Links.Add(c1TopicLink);
					if (!A_0.OOooO._o0_..oO0o0o.O_0o.().Pages[0].PageVisible)
					{
						A_0.OOooO._o0_..oO0o0o.O_0o.().Pages[0].PageVisible = true;
					}
					A_0.OOooO._o0_..oOoO.0.(oOO_O.O._0oOOoooOoO.(), oOO_O.o00o0_O_.____.(), A_3, oOO_O.o0_o.00o__O.(), oOO_O.O___o.O0Ooo_0O.(), oOO_O.o0_o.00o__O.(), 0);
				}
				DataRow dataRow = A_0.o.0_0O..NewRow();
				dataRow["MeetingKey"] = A_2;
				dataRow["Hostess"] = A_3;
				dataRow["MeetingName"] = A_1;
				dataRow["DateTime"] = A_6;
				dataRow["Description"] = A_4;
				dataRow["Members"] = A_5;
				dataRow["Finish"] = false;
				A_0.o.0_0O..Rows.Add(dataRow);
				A_0.o.0_0O..Update(new DataRow[]
				{
					dataRow
				});
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001661 RID: 5729 RVA: 0x0009FAF8 File Offset: 0x0009DCF8
		private static void <<EMPTY_NAME>>(IMClient A_0, string A_1)
		{
			oOO_O oOO_O = A_0.oOo_o____o.o.[A_1];
			A_0.oOo_o____o.o..Remove(A_1);
			DataRow[] array = A_0.o.0_0O..Select("[MeetingKey] = '" + oOO_O.o00o0_O_.____.() + "'", "");
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					array[i]["Finish"] = true;
				}
				new OleDbCommand("Update Meetings Set [Finish] = True Where [MeetingKey] = '" + oOO_O.o00o0_O_.____.() + "'", A_0.OoO.000O0o.).ExecuteNonQuery();
			}
			if (A_0.OOooO._o0_. != null && A_0.OOooO._o0_..O__0ooo.o.)
			{
				f4 ooooO._o0_. = A_0.OOooO._o0_.;
				if (ooooO._o0_..o0O_oO_OO0O.o. != null && ooooO._o0_..o0O_oO_OO0O.o..Tag == oOO_O)
				{
					ooooO._o0_..Oo_.oOoo00_.().Rows.Count = 0;
					ooooO._o0_..oO0o0o.O_0o.().Rows.Count = 0;
				}
				C1TopicLink c1TopicLink = ooooO._o0_..oO0o0o.O_0o.().Pages[0].FindLinkByTag(oOO_O);
				if (c1TopicLink != null)
				{
					ooooO._o0_..oO0o0o.O_0o.().Pages[0].Links.Remove(c1TopicLink);
					if (ooooO._o0_..oO0o0o.O_0o.().Pages[0].Links.Count == 0)
					{
						ooooO._o0_..oO0o0o.O_0o.().Pages[0].PageVisible = false;
					}
				}
				if (ooooO._o0_..Oo_.oOoo00_.().Pages.Count > 0)
				{
					int num = ooooO._o0_..Oo_.oOoo00_.().Pages.Count - 1;
					for (int j = 0; j <= num; j++)
					{
						C1TopicPage c1TopicPage = ooooO._o0_..Oo_.oOoo00_.().Pages[j];
						try
						{
							foreach (object obj in c1TopicPage.Links)
							{
								C1TopicLink c1TopicLink2 = (C1TopicLink)obj;
								if (Operators.CompareString(((o000_oo00o0O)c1TopicLink2.Tag).o0_O._o_0_0O0.(), A_1, true) == 0)
								{
									((o000_oo00o0O)c1TopicLink2.Tag).oO.__o0_00.(true);
									c1TopicLink2.ImageIndex = 13;
									if (ooooO._o0_..o0O_oO_OO0O.o. == null || ooooO._o0_..o0O_oO_OO0O.o. == c1TopicLink2)
									{
										ooooO._o0_..OOO0OO0.O.().Enabled = false;
										ooooO._o0_..OOo_0oo__0.O_O.().Enabled = false;
										ooooO._o0_..oo._OOOOO_oo__.().Enabled = false;
										ooooO._o0_..oo0O.oOoO00__O.().Enabled = false;
										ooooO._o0_..OOO00____oo.O.().Enabled = false;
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
					}
				}
			}
		}

		// Token: 0x06001662 RID: 5730 RVA: 0x0009FD84 File Offset: 0x0009DF84
		private static void <<EMPTY_NAME>>(UDPClient A_0)
		{
			object o.ooo_O. = A_0.O.ooo_O.;
			lock (o.ooo_O.)
			{
				if (A_0.O.ooo_O..Count > 0)
				{
					UDPClient.OOO_O_OO ooo_O_OO = A_0.O.ooo_O..Dequeue();
					UDPClient_MessageReceived udpclient_MessageReceived = new UDPClient_MessageReceived(A_0, ooo_O_OO);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "UDPClient_ReceivedMessage", new object[]
					{
						udpclient_MessageReceived
					}, true, "项目", false);
					if (Operators.CompareString(udpclient_MessageReceived.ReturnValue, "", true) > 0)
					{
						byte[] bytes = A_0.o.0O_oO000..GetBytes(udpclient_MessageReceived.ReturnValue);
						A_0.O.ooo_O..Send(bytes, bytes.Length, ooo_O_OO.O.ooo_O.());
					}
					else if (udpclient_MessageReceived.ReturnBytes != null)
					{
						A_0.O.ooo_O..Send(udpclient_MessageReceived.ReturnBytes, udpclient_MessageReceived.ReturnBytes.Length, ooo_O_OO.O.ooo_O.());
					}
				}
			}
			if (A_0.O.ooo_O..Count > 0)
			{
				o0000O___0.O_00o._O.(A_0);
			}
		}

		// Token: 0x06001663 RID: 5731 RVA: 0x0009FE84 File Offset: 0x0009E084
		internal static IPEndPoint <<EMPTY_NAME>>(string A_0)
		{
			string[] array = A_0.Split(new char[]
			{
				':'
			});
			return new IPEndPoint(IPAddress.Parse(array[0]), Conversions.ToInteger(array[1]));
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x0009FEB8 File Offset: 0x0009E0B8
		internal static void <<EMPTY_NAME>>(UdpClient A_0)
		{
			A_0.Client.IOControl(-1744830452, new byte[]
			{
				Convert.ToByte(false)
			}, null);
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x0009FEDC File Offset: 0x0009E0DC
		internal static string <<EMPTY_NAME>>()
		{
			foreach (IPAddress ipaddress in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
			{
				if (ipaddress.AddressFamily == AddressFamily.InterNetwork && ipaddress.ToString().StartsWith("192.168."))
				{
					return ipaddress.ToString();
				}
			}
			return "";
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x0009FF36 File Offset: 0x0009E136
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return A_0.Replace("\v", "").Replace("\f", "").Trim();
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x0009FF5C File Offset: 0x0009E15C
		internal static string <<EMPTY_NAME>>(IMBuddy A_0)
		{
			string result;
			if (A_0 is OOO_0)
			{
				result = ((OOO_0)A_0).o0.o_O_Oo_00o_.();
			}
			else if (A_0 is oOO_O)
			{
				result = ((oOO_O)A_0).o00o0_O_.____.();
			}
			else
			{
				result = A_0.Name;
			}
			return result;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x0009FFA0 File Offset: 0x0009E1A0
		internal static string <<EMPTY_NAME>>(long A_0)
		{
			double num = (double)(A_0 / 1024L);
			string result;
			if (num < 1000.0)
			{
				result = num.ToString() + "K";
			}
			else
			{
				result = Strings.Format((double)A_0 / 1024.0 / 1024.0, "0.00") + "M";
			}
			return result;
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x000A0008 File Offset: 0x0009E208
		internal static UdpClient <<EMPTY_NAME>>(IMServer A_0)
		{
			object obj = o0000O___0.ooo__O00.0.;
			ObjectFlowControl.CheckForSyncLockOnValueType(obj);
			UdpClient result;
			lock (obj)
			{
				int num = A_0.Oo.0o0_OO0O0oo.;
				int num2 = A_0.oO__o00._o.;
				if (num == -1 && num2 == -1)
				{
					result = o0000O___0.OO0_.0_.(A_0, 0);
				}
				else
				{
					if (num == -1)
					{
						num = 1024;
					}
					if (num2 == -1)
					{
						num2 = 65535;
					}
					IPGlobalProperties ipglobalProperties = IPGlobalProperties.GetIPGlobalProperties();
					IPEndPoint[] activeTcpListeners = ipglobalProperties.GetActiveTcpListeners();
					IPEndPoint[] activeUdpListeners = ipglobalProperties.GetActiveUdpListeners();
					TcpConnectionInformation[] activeTcpConnections = ipglobalProperties.GetActiveTcpConnections();
					List<int> list = new List<int>();
					foreach (IPEndPoint ipendPoint in activeTcpListeners)
					{
						list.Add(ipendPoint.Port);
					}
					foreach (IPEndPoint ipendPoint2 in activeUdpListeners)
					{
						list.Add(ipendPoint2.Port);
					}
					foreach (TcpConnectionInformation tcpConnectionInformation in activeTcpConnections)
					{
						list.Add(tcpConnectionInformation.LocalEndPoint.Port);
					}
					int num3 = num;
					int num4 = num2;
					for (int l = num3; l <= num4; l++)
					{
						if (!list.Contains(l))
						{
							UdpClient udpClient = o0000O___0.OO0_.0_.(A_0, l);
							if (udpClient != null)
							{
								return udpClient;
							}
						}
					}
					O0_0_O__.o0OOo__._o.(new Exception("指定的端口范围已全部占用，无法接入新的请求！"), "");
					result = null;
				}
			}
			return result;
		}

		// Token: 0x0600166A RID: 5738 RVA: 0x000A0184 File Offset: 0x0009E384
		internal static UdpClient <<EMPTY_NAME>>(IMServer A_0, int A_1)
		{
			if (o0000O___0.ooo__O00.0. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref o0000O___0.ooo__O00.0., new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(o0000O___0.ooo__O00.0., ref flag);
				if (o0000O___0.ooo__O00.0..State == 0)
				{
					o0000O___0.ooo__O00.0..State = 2;
					o0000O___0.ooo__O00.0. = new StringBuilder();
				}
				else if (o0000O___0.ooo__O00.0..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				o0000O___0.ooo__O00.0..State = 1;
				if (flag)
				{
					Monitor.Exit(o0000O___0.ooo__O00.0.);
				}
			}
			UdpClient result;
			try
			{
				IPEndPoint localEP;
				if (Operators.CompareString(A_0.ServerIP, "", true) == 0)
				{
					localEP = new IPEndPoint(IPAddress.Any, A_1);
				}
				else
				{
					localEP = new IPEndPoint(IPAddress.Parse(A_0.ServerIP), A_1);
				}
				o0000O___0.ooo__O00.0..Append(Conversions.ToString(A_1) + ",");
				result = new UdpClient(localEP);
			}
			catch (Exception ex)
			{
				o0000O___0.ooo__O00.0..Append("error,");
				result = null;
			}
			return result;
		}

		// Token: 0x040008FB RID: 2299
		internal static string <<EMPTY_NAME>> = "Yn9laz04yt+eA5JRIe5b+JeWX8onK2CJCAx9aF/UPeMoJCo+89kYkL9BsDTL8cWgpohfMeOYzG0=";

		// Token: 0x040008FC RID: 2300
		private static object <<EMPTY_NAME>> = RuntimeHelpers.GetObjectValue(new object());

		// Token: 0x040008FD RID: 2301
		private static StringBuilder <<EMPTY_NAME>>;

		// Token: 0x040008FE RID: 2302
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x020001D3 RID: 467
		internal class O_ooo
		{
			// Token: 0x0600166B RID: 5739 RVA: 0x000A02A0 File Offset: 0x0009E4A0
			internal O_ooo(string[] A_0, IMServer A_1, O_oO_ A_2)
			{
				this.o.Ooo. = A_0;
				this.o.Ooo. = A_1;
				this.o.Ooo. = A_2;
			}

			// Token: 0x0600166C RID: 5740 RVA: 0x000A02C0 File Offset: 0x0009E4C0
			internal void <<EMPTY_NAME>>()
			{
				string text = "";
				this.o.Ooo..o0OO.oo..AcquireReaderLock(-1);
				try
				{
					try
					{
						foreach (string text2 in this.o.Ooo..Users[this.o.Ooo.[1]].Buddies)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += "\v";
							}
							IMUser imuser = null;
							object users = this.o.Ooo..Users;
							lock (users)
							{
								if (this.o.Ooo..Users.Contains(text2))
								{
									imuser = this.o.Ooo..Users[text2];
								}
							}
							if (imuser == null)
							{
								text = text + "^\t" + text2;
							}
							else
							{
								text = string.Concat(new string[]
								{
									text,
									"^\t",
									text2,
									"\t",
									imuser.WanIP.ToString(),
									"\t",
									imuser.oO_o0O.0__OO.,
									"\t",
									imuser.LanIPAddress
								});
								if (text.Length > 500)
								{
									this.o.Ooo..o0O.ooo0_0.(this.o.Ooo..OoO_oOo.00o00o.(), text);
									text = "";
									Thread.Sleep(1);
								}
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					if (Operators.CompareString(text, "", true) > 0)
					{
						this.o.Ooo..o0O.ooo0_0.(this.o.Ooo..OoO_oOo.00o00o.(), text);
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					this.o.Ooo..o0OO.oo..ReleaseReaderLock();
				}
			}

			// Token: 0x040008FF RID: 2303
			private string[] <<EMPTY_NAME>>;

			// Token: 0x04000900 RID: 2304
			private IMServer <<EMPTY_NAME>>;

			// Token: 0x04000901 RID: 2305
			private O_oO_ <<EMPTY_NAME>>;
		}

		// Token: 0x020001D4 RID: 468
		internal class O0oo0_O_O0o
		{
			// Token: 0x0600166D RID: 5741 RVA: 0x000A04EC File Offset: 0x0009E6EC
			internal O0oo0_O_O0o(IMServer A_0, string A_1, IPEndPoint A_2)
			{
				this.ooo__O00.0. = A_0;
				this.ooo__O00.0. = A_1;
				this.ooo__O00.0. = A_2;
			}

			// Token: 0x0600166E RID: 5742 RVA: 0x000A050C File Offset: 0x0009E70C
			internal void <<EMPTY_NAME>>()
			{
				this.ooo__O00.0..o0OO.oo..AcquireReaderLock(-1);
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					char value = '\v';
					try
					{
						foreach (o000_oo00o0O o000_oo00o0O in this.ooo__O00.0..MeetingInfos.Values)
						{
							if (o000_oo00o0O.oO0O0o__.O0__.().Contains(this.ooo__O00.0.))
							{
								if (stringBuilder.Length > 0)
								{
									stringBuilder.Append('\f');
								}
								stringBuilder.Append(string.Concat(new string[]
								{
									"*",
									Conversions.ToString(value),
									o000_oo00o0O.oO0O0o__.O0__.(),
									Conversions.ToString(value),
									o000_oo00o0O.OOO.0___oO.(),
									Conversions.ToString(value),
									o000_oo00o0O.O0.o00ooO000O.(),
									Conversions.ToString(value),
									o000_oo00o0O.o0_O._o_0_0O0.(),
									Conversions.ToString(value),
									o000_oo00o0O.O_O._oo0O.(),
									Conversions.ToString(value),
									Strings.Format(o000_oo00o0O.oO0O0o__.O0__.(), "MM/dd/yyyy HH:mm:ss")
								}));
							}
						}
					}
					finally
					{
						Dictionary<string, o000_oo00o0O>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					DataTable dataTable = new DataTable();
					this.ooo__O00.0..o0O.Oo..SelectCommand.CommandText = "Select * From [Messages] Where [Receiver] = '" + this.ooo__O00.0. + "'";
					this.ooo__O00.0..o0O.Oo..Fill(dataTable);
					foreach (DataRow dataRow in dataTable.Select("", "[Time]"))
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append('\f');
						}
						stringBuilder.Append(dataRow["Content"].ToString() + "\v" + Strings.Format(Conversions.ToDate(dataRow["Time"]), "MM/dd/yyyy HH:mm:ss"));
					}
					if (stringBuilder.Length > 0)
					{
						if (new oOo0OOO_O(this.ooo__O00.0., this.ooo__O00.0., stringBuilder.ToString()).oo0__o.oo0O00O.())
						{
							new OleDbCommand("Delete From [Messages] Where [Receiver] = '" + this.ooo__O00.0. + "'", this.ooo__O00.0..o0O.Oo.).ExecuteNonQuery();
						}
					}
					else
					{
						this.ooo__O00.0..o0O.ooo0_0.(this.ooo__O00.0., "None");
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					this.ooo__O00.0..o0OO.oo..ReleaseReaderLock();
				}
			}

			// Token: 0x04000902 RID: 2306
			private IMServer <<EMPTY_NAME>>;

			// Token: 0x04000903 RID: 2307
			private string <<EMPTY_NAME>>;

			// Token: 0x04000904 RID: 2308
			private IPEndPoint <<EMPTY_NAME>>;
		}
	}
}
