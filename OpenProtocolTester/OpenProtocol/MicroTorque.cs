using System;
using System.ComponentModel;
using System.Globalization;

namespace OpenProtocol
{
	// Token: 0x02000038 RID: 56
	public static class MicroTorque
	{
		// Token: 0x060001BF RID: 447 RVA: 0x00009E44 File Offset: 0x00008044
		public static string ParamValueToString(string value, MicroTorque.ParamDataTypes dataType)
		{
			switch (dataType)
			{
			case MicroTorque.ParamDataTypes.UInt:
				return uint.Parse(value).ToString();
			case MicroTorque.ParamDataTypes.Int:
				return int.Parse(value).ToString();
			case (MicroTorque.ParamDataTypes)3:
			case MicroTorque.ParamDataTypes.String:
				break;
			case MicroTorque.ParamDataTypes.DateTime:
			{
				DateTime dateTime;
				if (!DateTime.TryParseExact(value, "yyyy-MM-dd:HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out dateTime))
				{
					dateTime = DateTime.Parse(value);
				}
				return dateTime.ToString("G");
			}
			default:
				if (dataType == MicroTorque.ParamDataTypes.ScientificFloat)
				{
					return float.Parse(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
				}
				break;
			}
			return value;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009EF0 File Offset: 0x000080F0
		public static string UnitTypeToString(MicroTorque.ParamUnitTypes unit)
		{
			if (unit <= MicroTorque.ParamUnitTypes.Degrees)
			{
				if (unit == MicroTorque.ParamUnitTypes.Nm)
				{
					return "Nm";
				}
				if (unit == MicroTorque.ParamUnitTypes.Degrees)
				{
					return "°";
				}
			}
			else
			{
				if (unit == MicroTorque.ParamUnitTypes.mNm)
				{
					return "mNm";
				}
				if (unit == MicroTorque.ParamUnitTypes.Seconds)
				{
					return "s";
				}
				if (unit == MicroTorque.ParamUnitTypes.Celcius)
				{
					return "°C";
				}
			}
			return "";
		}

		// Token: 0x04000102 RID: 258
		public static readonly OpMessageFactory.OpMessageTableEntry[] MessageTable = new OpMessageFactory.OpMessageTableEntry[]
		{
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1,
				Revision = 6,
				MessageType = typeof(MID0001_CommunicationStart_Rev6)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2,
				Revision = 6,
				MessageType = typeof(MID0002_CommunicationStartAck_Rev6)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 3,
				Revision = 1,
				MessageType = typeof(MID0003_CommunicationStop_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 4,
				Revision = 1,
				MessageType = typeof(MID0004_ApplicationNack_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 5,
				Revision = 1,
				MessageType = typeof(MID0005_ApplicationAck_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 6,
				Revision = 1,
				MessageType = typeof(MID0006_ApplicationDataMessageRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 8,
				Revision = 1,
				MessageType = typeof(MID0008_ApplicationDataMessageSubscribe_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 9,
				Revision = 1,
				MessageType = typeof(MID0009_ApplicationDataMessageUnsubscribe_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 10,
				Revision = 1,
				MessageType = typeof(MID0010_ParameterSetIdRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 11,
				Revision = 1,
				MessageType = typeof(MID0011_ParameterSetIdReply_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 15,
				Revision = 1,
				MessageType = typeof(MID0015_ParameterSetSelected_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 18,
				Revision = 1,
				MessageType = typeof(MID0018_SelectParameterSet_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 30,
				Revision = 2,
				MessageType = typeof(MID0030_JobIdRequest_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 31,
				Revision = 2,
				MessageType = typeof(MID0031_JobIdReply_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 38,
				Revision = 2,
				MessageType = typeof(MID0038_SelectJob_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 40,
				Revision = 5,
				MessageType = typeof(MID0040_ToolDataRequest_Rev5)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 41,
				Revision = 5,
				MessageType = typeof(MID0041_ToolDataReply_Rev5)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 76,
				Revision = 2,
				MessageType = typeof(MID0076_AlarmStatus_Rev2)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 78,
				Revision = 1,
				MessageType = typeof(MID0078_AcknowledgeAlarm_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 80,
				Revision = 1,
				MessageType = typeof(MID0080_ReadTimeRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 81,
				Revision = 1,
				MessageType = typeof(MID0081_ReadTimeReply_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 82,
				Revision = 1,
				MessageType = typeof(MID0082_SetTime_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 150,
				Revision = 1,
				MessageType = typeof(MID0150_IdentifierDownloadRequest_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 221,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID0221_DigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 224,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID0224_SetDigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 225,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID0225_ResetDigitalInputFunction_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2500,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID2500_TighteningProgramDownload_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 2501,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID2501_TighteningProgramUpload_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 900,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID0900_TraceCurveData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 901,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID0901_TracePlotParameters_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1201,
				Revision = 1,
				MessageType = typeof(MID1201_OperationResultOverallData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 1202,
				Revision = 1,
				MessageType = typeof(MicroTorque.MID1202_OperationResultObjectData_Rev1)
			},
			new OpMessageFactory.OpMessageTableEntry
			{
				MID = 9999,
				Revision = 1,
				MessageType = typeof(MID9999_KeepAlive_Rev1)
			}
		};

		// Token: 0x02000039 RID: 57
		public enum InputFunctions
		{
			// Token: 0x04000104 RID: 260
			StartTightening = 1,
			// Token: 0x04000105 RID: 261
			StartLoosening = 3,
			// Token: 0x04000106 RID: 262
			StopOperation = 5,
			// Token: 0x04000107 RID: 263
			Reset,
			// Token: 0x04000108 RID: 264
			DisableCommunication,
			// Token: 0x04000109 RID: 265
			DisableTool,
			// Token: 0x0400010A RID: 266
			InitializeTool,
			// Token: 0x0400010B RID: 267
			DisconnectTool,
			// Token: 0x0400010C RID: 268
			ClearEvent,
			// Token: 0x0400010D RID: 269
			ClearAllEvents,
			// Token: 0x0400010E RID: 270
			StartBatchSequence = 21,
			// Token: 0x0400010F RID: 271
			AbortBatchSequence,
			// Token: 0x04000110 RID: 272
			IncrementBatch,
			// Token: 0x04000111 RID: 273
			DecrementBatch,
			// Token: 0x04000112 RID: 274
			ResetBatch,
			// Token: 0x04000113 RID: 275
			BseqInputPin1,
			// Token: 0x04000114 RID: 276
			BseqInputPin2,
			// Token: 0x04000115 RID: 277
			BseqInputPin3,
			// Token: 0x04000116 RID: 278
			BseqInputPin4,
			// Token: 0x04000117 RID: 279
			BseqInputPin5,
			// Token: 0x04000118 RID: 280
			BseqInputPin6,
			// Token: 0x04000119 RID: 281
			BseqInputPin7,
			// Token: 0x0400011A RID: 282
			BseqInputPin8,
			// Token: 0x0400011B RID: 283
			BseqInputPin9,
			// Token: 0x0400011C RID: 284
			BseqInputPin10,
			// Token: 0x0400011D RID: 285
			BseqInputPin11,
			// Token: 0x0400011E RID: 286
			BseqInputPin12,
			// Token: 0x0400011F RID: 287
			Standby,
			// Token: 0x04000120 RID: 288
			Reboot,
			// Token: 0x04000121 RID: 289
			IncBatchSequence,
			// Token: 0x04000122 RID: 290
			DecBatchSequence
		}

		// Token: 0x0200003A RID: 58
		public enum ParamDataTypes
		{
			// Token: 0x04000124 RID: 292
			UInt = 1,
			// Token: 0x04000125 RID: 293
			Int,
			// Token: 0x04000126 RID: 294
			String = 4,
			// Token: 0x04000127 RID: 295
			DateTime,
			// Token: 0x04000128 RID: 296
			Boolean,
			// Token: 0x04000129 RID: 297
			ScientificFloat = 90
		}

		// Token: 0x0200003B RID: 59
		public enum ParamUnitTypes
		{
			// Token: 0x0400012B RID: 299
			None,
			// Token: 0x0400012C RID: 300
			Nm,
			// Token: 0x0400012D RID: 301
			Percent = 9,
			// Token: 0x0400012E RID: 302
			Degrees = 50,
			// Token: 0x0400012F RID: 303
			mNm = 90,
			// Token: 0x04000130 RID: 304
			rpm = 101,
			// Token: 0x04000131 RID: 305
			Seconds = 200,
			// Token: 0x04000132 RID: 306
			Celcius = 251
		}

		// Token: 0x0200003C RID: 60
		public enum ResultParamIds
		{
			// Token: 0x04000134 RID: 308
			ResultId = 30200,
			// Token: 0x04000135 RID: 309
			ResultType,
			// Token: 0x04000136 RID: 310
			ResultCode,
			// Token: 0x04000137 RID: 311
			StartTime,
			// Token: 0x04000138 RID: 312
			ErrorStepnumber,
			// Token: 0x04000139 RID: 313
			ErrorCode,
			// Token: 0x0400013A RID: 314
			ErrorValue,
			// Token: 0x0400013B RID: 315
			ControllerSerial,
			// Token: 0x0400013C RID: 316
			ControllerName,
			// Token: 0x0400013D RID: 317
			ControllerId,
			// Token: 0x0400013E RID: 318
			StationName,
			// Token: 0x0400013F RID: 319
			StationId,
			// Token: 0x04000140 RID: 320
			LineName,
			// Token: 0x04000141 RID: 321
			LineId,
			// Token: 0x04000142 RID: 322
			ToolSerial,
			// Token: 0x04000143 RID: 323
			ToolName,
			// Token: 0x04000144 RID: 324
			PsetNumber,
			// Token: 0x04000145 RID: 325
			PsetName,
			// Token: 0x04000146 RID: 326
			PsetRevision,
			// Token: 0x04000147 RID: 327
			PsetCreationDate,
			// Token: 0x04000148 RID: 328
			PsetModifiedDate,
			// Token: 0x04000149 RID: 329
			BseqNumber,
			// Token: 0x0400014A RID: 330
			BseqName,
			// Token: 0x0400014B RID: 331
			BseqRevision,
			// Token: 0x0400014C RID: 332
			BseqCreationDate,
			// Token: 0x0400014D RID: 333
			BseqModifiedDate,
			// Token: 0x0400014E RID: 334
			BseqStepCount,
			// Token: 0x0400014F RID: 335
			BseqStepNumber,
			// Token: 0x04000150 RID: 336
			BatchSize,
			// Token: 0x04000151 RID: 337
			Batchcount,
			// Token: 0x04000152 RID: 338
			PeakTorque,
			// Token: 0x04000153 RID: 339
			TotalAngle,
			// Token: 0x04000154 RID: 340
			TotalDuration,
			// Token: 0x04000155 RID: 341
			ToolTemperature,
			// Token: 0x04000156 RID: 342
			TotalAngleStatus,
			// Token: 0x04000157 RID: 343
			TotalDurationStatus,
			// Token: 0x04000158 RID: 344
			FinalTorqueType,
			// Token: 0x04000159 RID: 345
			FinalTorque,
			// Token: 0x0400015A RID: 346
			FinalAngle,
			// Token: 0x0400015B RID: 347
			FinalAngle_type,
			// Token: 0x0400015C RID: 348
			FinalReportStep,
			// Token: 0x0400015D RID: 349
			FinalTorqueStatus,
			// Token: 0x0400015E RID: 350
			FinalAngleStatus,
			// Token: 0x0400015F RID: 351
			TorqueTuning,
			// Token: 0x04000160 RID: 352
			CustomIdKey1,
			// Token: 0x04000161 RID: 353
			CustomIdValue1,
			// Token: 0x04000162 RID: 354
			CustomIdKey2,
			// Token: 0x04000163 RID: 355
			CustomIdValue2,
			// Token: 0x04000164 RID: 356
			CustomIdKey3,
			// Token: 0x04000165 RID: 357
			CustomIdValue3,
			// Token: 0x04000166 RID: 358
			CustomIdKey4,
			// Token: 0x04000167 RID: 359
			CustomIdValue4,
			// Token: 0x04000168 RID: 360
			StepStart = 30300,
			// Token: 0x04000169 RID: 361
			StepStepType,
			// Token: 0x0400016A RID: 362
			StepPeakTorque,
			// Token: 0x0400016B RID: 363
			StepAngle,
			// Token: 0x0400016C RID: 364
			StepDuration,
			// Token: 0x0400016D RID: 365
			StepTransitionTorque,
			// Token: 0x0400016E RID: 366
			StepTighteningMethod,
			// Token: 0x0400016F RID: 367
			StepTighteningAngle,
			// Token: 0x04000170 RID: 368
			StepClampTorque,
			// Token: 0x04000171 RID: 369
			StepClampAngle,
			// Token: 0x04000172 RID: 370
			StepTorqueStatus,
			// Token: 0x04000173 RID: 371
			StepAngleStatus,
			// Token: 0x04000174 RID: 372
			StepDurationStatus,
			// Token: 0x04000175 RID: 373
			StepTighteningAngleStatus,
			// Token: 0x04000176 RID: 374
			StepClampTorqueStatus,
			// Token: 0x04000177 RID: 375
			StepClampAngleStatus,
			// Token: 0x04000178 RID: 376
			StepSeatingPoint
		}

		// Token: 0x0200003D RID: 61
		public enum PsetParamIds
		{
			// Token: 0x0400017A RID: 378
			StepCount = 30001,
			// Token: 0x0400017B RID: 379
			Name,
			// Token: 0x0400017C RID: 380
			Revision,
			// Token: 0x0400017D RID: 381
			Created,
			// Token: 0x0400017E RID: 382
			Modified,
			// Token: 0x0400017F RID: 383
			ConfiguredToolType,
			// Token: 0x04000180 RID: 384
			ConfiguredToolName,
			// Token: 0x04000181 RID: 385
			MinTime,
			// Token: 0x04000182 RID: 386
			MaxTime,
			// Token: 0x04000183 RID: 387
			MinTotalAngle,
			// Token: 0x04000184 RID: 388
			MaxTotalAngle,
			// Token: 0x04000185 RID: 389
			LooseningTorque,
			// Token: 0x04000186 RID: 390
			LooseningAngle,
			// Token: 0x04000187 RID: 391
			LooseningSpeed,
			// Token: 0x04000188 RID: 392
			LooseningVacuumEnabled,
			// Token: 0x04000189 RID: 393
			LooseningGraphEnabled,
			// Token: 0x0400018A RID: 394
			LooseningStartDelay,
			// Token: 0x0400018B RID: 395
			GraphStartStep,
			// Token: 0x0400018C RID: 396
			TorqueTuning,
			// Token: 0x0400018D RID: 397
			FinalReportStep,
			// Token: 0x0400018E RID: 398
			FinalReportTorque,
			// Token: 0x0400018F RID: 399
			FinalReportAngle,
			// Token: 0x04000190 RID: 400
			BitSlipDetection,
			// Token: 0x04000191 RID: 401
			StepType = 30100,
			// Token: 0x04000192 RID: 402
			Speed,
			// Token: 0x04000193 RID: 403
			TransitionTorque,
			// Token: 0x04000194 RID: 404
			TransitionAngle,
			// Token: 0x04000195 RID: 405
			Direction,
			// Token: 0x04000196 RID: 406
			StepStartDelay,
			// Token: 0x04000197 RID: 407
			MinStepTime,
			// Token: 0x04000198 RID: 408
			MaxStepTime,
			// Token: 0x04000199 RID: 409
			VacuumEnabled,
			// Token: 0x0400019A RID: 410
			TargetAngle,
			// Token: 0x0400019B RID: 411
			MinTorqueLimit,
			// Token: 0x0400019C RID: 412
			MaxTorqueLimit,
			// Token: 0x0400019D RID: 413
			TargetTorque,
			// Token: 0x0400019E RID: 414
			MinAngleLimit,
			// Token: 0x0400019F RID: 415
			MaxAngleLimit,
			// Token: 0x040001A0 RID: 416
			TighteningAngleTrigger,
			// Token: 0x040001A1 RID: 417
			MinTighteningAngleLimit,
			// Token: 0x040001A2 RID: 418
			MaxTighteningAngleLimit,
			// Token: 0x040001A3 RID: 419
			SeatingAngleDisplacement,
			// Token: 0x040001A4 RID: 420
			GradientTriggerPoint,
			// Token: 0x040001A5 RID: 421
			MinClampAorqueLimit,
			// Token: 0x040001A6 RID: 422
			MaxClampAorqueLimit,
			// Token: 0x040001A7 RID: 423
			MinClampAngleLimit,
			// Token: 0x040001A8 RID: 424
			MaxClampAngleLimit,
			// Token: 0x040001A9 RID: 425
			FinalTighteningMethod,
			// Token: 0x040001AA RID: 426
			ClampTorque,
			// Token: 0x040001AB RID: 427
			ClampAngle
		}

		// Token: 0x0200003E RID: 62
		public enum GraphParamIds
		{
			// Token: 0x040001AD RID: 429
			SeatingIndex = 30400,
			// Token: 0x040001AE RID: 430
			SeatingDetectedIndex,
			// Token: 0x040001AF RID: 431
			SnugIndex,
			// Token: 0x040001B0 RID: 432
			SnugDetectedIndex,
			// Token: 0x040001B1 RID: 433
			FinalPeakTorqueIndex,
			// Token: 0x040001B2 RID: 434
			FinalClampTorqueIndex,
			// Token: 0x040001B3 RID: 435
			SeatingValue = 30420,
			// Token: 0x040001B4 RID: 436
			SeatingDetectedValue,
			// Token: 0x040001B5 RID: 437
			SnugValue,
			// Token: 0x040001B6 RID: 438
			SnugDetectedValue,
			// Token: 0x040001B7 RID: 439
			FinalPeakTorqueValue,
			// Token: 0x040001B8 RID: 440
			FinalClampTorqueValue
		}

		// Token: 0x0200003F RID: 63
		public class MID0221_DigitalInputFunction_Rev1 : OpMessage
		{
			// Token: 0x060001C2 RID: 450 RVA: 0x0000A5A2 File Offset: 0x000087A2
			public MID0221_DigitalInputFunction_Rev1() : base(221, 1)
			{
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x0000A5B4 File Offset: 0x000087B4
			// (set) Token: 0x060001C4 RID: 452 RVA: 0x0000A5CB File Offset: 0x000087CB
			[ParseInfo(1, 5, ParseInfoAttribute.ContentType.ParameterizedInteger)]
			public MicroTorque.InputFunctions DigitalInputFunction { get; set; }

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000A5D4 File Offset: 0x000087D4
			// (set) Token: 0x060001C6 RID: 454 RVA: 0x0000A5EB File Offset: 0x000087EB
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.ParameterizedInteger)]
			public int DigitalInputFunctionStatus { get; set; }
		}

		// Token: 0x02000040 RID: 64
		public class MID0224_SetDigitalInputFunction_Rev1 : OpMessage
		{
			// Token: 0x060001C7 RID: 455 RVA: 0x0000A5F4 File Offset: 0x000087F4
			public MID0224_SetDigitalInputFunction_Rev1() : base(224, 1)
			{
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000A608 File Offset: 0x00008808
			// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000A61F File Offset: 0x0000881F
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.InputFunctions DigitalInputFunction { get; set; }
		}

		// Token: 0x02000041 RID: 65
		public class MID0225_ResetDigitalInputFunction_Rev1 : OpMessage
		{
			// Token: 0x060001CA RID: 458 RVA: 0x0000A628 File Offset: 0x00008828
			public MID0225_ResetDigitalInputFunction_Rev1() : base(225, 1)
			{
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x060001CB RID: 459 RVA: 0x0000A63C File Offset: 0x0000883C
			// (set) Token: 0x060001CC RID: 460 RVA: 0x0000A653 File Offset: 0x00008853
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.InputFunctions DigitalInputFunction { get; set; }
		}

		// Token: 0x02000042 RID: 66
		public class MID0900_TraceCurveData_Rev1 : OpMessage
		{
			// Token: 0x060001CD RID: 461 RVA: 0x0000A65C File Offset: 0x0000885C
			public MID0900_TraceCurveData_Rev1() : base(900, 1)
			{
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x060001CE RID: 462 RVA: 0x0000A670 File Offset: 0x00008870
			// (set) Token: 0x060001CF RID: 463 RVA: 0x0000A687 File Offset: 0x00008887
			[ParseInfo(1, 10, ParseInfoAttribute.ContentType.Integer)]
			public int ResultDataId { get; set; }

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000A690 File Offset: 0x00008890
			// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000A6A7 File Offset: 0x000088A7
			[ParseInfo(2, 19, ParseInfoAttribute.ContentType.String)]
			public string TimeStamp { get; set; }

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x060001D2 RID: 466 RVA: 0x0000A6B0 File Offset: 0x000088B0
			// (set) Token: 0x060001D3 RID: 467 RVA: 0x0000A6C7 File Offset: 0x000088C7
			[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
			public int DataFieldCount { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000A6D0 File Offset: 0x000088D0
			// (set) Token: 0x060001D5 RID: 469 RVA: 0x0000A6E7 File Offset: 0x000088E7
			[ParseInfo(4, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 3)]
			public VariableData[] DataFields { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000A6F0 File Offset: 0x000088F0
			// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000A707 File Offset: 0x00008907
			[ParseInfo(5, 2, ParseInfoAttribute.ContentType.Integer)]
			public int TraceType { get; set; }

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000A710 File Offset: 0x00008910
			// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000A727 File Offset: 0x00008927
			[ParseInfo(6, 2, ParseInfoAttribute.ContentType.Integer)]
			public int TransducerId { get; set; }

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x060001DA RID: 474 RVA: 0x0000A730 File Offset: 0x00008930
			// (set) Token: 0x060001DB RID: 475 RVA: 0x0000A747 File Offset: 0x00008947
			[ParseInfo(7, 3, ParseInfoAttribute.ContentType.Integer)]
			public int Unit { get; set; }

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x060001DC RID: 476 RVA: 0x0000A750 File Offset: 0x00008950
			// (set) Token: 0x060001DD RID: 477 RVA: 0x0000A767 File Offset: 0x00008967
			[ParseInfo(8, 3, ParseInfoAttribute.ContentType.Integer)]
			public int ParameterFieldCount { get; set; }

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x060001DE RID: 478 RVA: 0x0000A770 File Offset: 0x00008970
			// (set) Token: 0x060001DF RID: 479 RVA: 0x0000A787 File Offset: 0x00008987
			[ParseInfo(9, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 8)]
			public VariableData[] ParameterFields { get; set; }

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x060001E0 RID: 480 RVA: 0x0000A790 File Offset: 0x00008990
			// (set) Token: 0x060001E1 RID: 481 RVA: 0x0000A7A7 File Offset: 0x000089A7
			[ParseInfo(10, 3, ParseInfoAttribute.ContentType.Integer)]
			public int ResolutionFieldCount { get; set; }

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000A7B0 File Offset: 0x000089B0
			// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000A7C7 File Offset: 0x000089C7
			[ParseInfo(11, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 10)]
			public ResolutionData[] ResolutionFields { get; set; }

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000A7D0 File Offset: 0x000089D0
			// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000A7E7 File Offset: 0x000089E7
			[ParseInfo(12, 5, ParseInfoAttribute.ContentType.Integer)]
			public int SampleCount { get; set; }

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000A7F0 File Offset: 0x000089F0
			// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000A807 File Offset: 0x00008A07
			[ParseInfo(13, 2, ParseInfoAttribute.ContentType.Binary, RepeatCountRef = 12)]
			public short[] Samples { get; set; }
		}

		// Token: 0x02000043 RID: 67
		public class MID0901_TracePlotParameters_Rev1 : OpMessage
		{
			// Token: 0x060001E8 RID: 488 RVA: 0x0000A810 File Offset: 0x00008A10
			public MID0901_TracePlotParameters_Rev1() : base(901, 1)
			{
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x060001E9 RID: 489 RVA: 0x0000A824 File Offset: 0x00008A24
			// (set) Token: 0x060001EA RID: 490 RVA: 0x0000A83B File Offset: 0x00008A3B
			[ParseInfo(1, 10, ParseInfoAttribute.ContentType.Integer)]
			public int ResultDataId { get; set; }

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x060001EB RID: 491 RVA: 0x0000A844 File Offset: 0x00008A44
			// (set) Token: 0x060001EC RID: 492 RVA: 0x0000A85B File Offset: 0x00008A5B
			[ParseInfo(2, 19, ParseInfoAttribute.ContentType.String)]
			public string TimeStamp { get; set; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x060001ED RID: 493 RVA: 0x0000A864 File Offset: 0x00008A64
			// (set) Token: 0x060001EE RID: 494 RVA: 0x0000A87B File Offset: 0x00008A7B
			[ParseInfo(3, 3, ParseInfoAttribute.ContentType.Integer)]
			public int DataFieldCount { get; set; }

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x060001EF RID: 495 RVA: 0x0000A884 File Offset: 0x00008A84
			// (set) Token: 0x060001F0 RID: 496 RVA: 0x0000A89B File Offset: 0x00008A9B
			[ParseInfo(4, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 3)]
			public MicroTorque.GraphParamData[] DataFields { get; set; }
		}

		// Token: 0x02000044 RID: 68
		public class MID1202_OperationResultObjectData_Rev1 : OpMessage
		{
			// Token: 0x060001F1 RID: 497 RVA: 0x0000A8A4 File Offset: 0x00008AA4
			public MID1202_OperationResultObjectData_Rev1() : base(1202, 1)
			{
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000A8B8 File Offset: 0x00008AB8
			// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000A8CF File Offset: 0x00008ACF
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public int TotalNoOfMessages { get; set; }

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000A8D8 File Offset: 0x00008AD8
			// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000A8EF File Offset: 0x00008AEF
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int MessageNo { get; set; }

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000A8F8 File Offset: 0x00008AF8
			// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000A90F File Offset: 0x00008B0F
			[ParseInfo(3, 10, ParseInfoAttribute.ContentType.String)]
			public string ResultDataId { get; set; }

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000A918 File Offset: 0x00008B18
			// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000A92F File Offset: 0x00008B2F
			[ParseInfo(4, 4, ParseInfoAttribute.ContentType.String)]
			public string ObjectId { get; set; }

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x060001FA RID: 506 RVA: 0x0000A938 File Offset: 0x00008B38
			// (set) Token: 0x060001FB RID: 507 RVA: 0x0000A94F File Offset: 0x00008B4F
			[ParseInfo(5, 3, ParseInfoAttribute.ContentType.Integer)]
			public string DataFieldCount { get; set; }

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x060001FC RID: 508 RVA: 0x0000A958 File Offset: 0x00008B58
			// (set) Token: 0x060001FD RID: 509 RVA: 0x0000A96F File Offset: 0x00008B6F
			[ParseInfo(6, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 5)]
			public MicroTorque.ResultParamData[] DataFields { get; set; }
		}

		// Token: 0x02000045 RID: 69
		public class MID2500_TighteningProgramDownload_Rev1 : OpMessage
		{
			// Token: 0x060001FE RID: 510 RVA: 0x0000A978 File Offset: 0x00008B78
			public MID2500_TighteningProgramDownload_Rev1() : base(2500, 1)
			{
			}

			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x060001FF RID: 511 RVA: 0x0000A98C File Offset: 0x00008B8C
			// (set) Token: 0x06000200 RID: 512 RVA: 0x0000A9A3 File Offset: 0x00008BA3
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public int NodeType { get; set; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000A9AC File Offset: 0x00008BAC
			// (set) Token: 0x06000202 RID: 514 RVA: 0x0000A9C3 File Offset: 0x00008BC3
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int DataFieldCount { get; set; }

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000A9CC File Offset: 0x00008BCC
			// (set) Token: 0x06000204 RID: 516 RVA: 0x0000A9E3 File Offset: 0x00008BE3
			[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
			public MicroTorque.PsetParamData[] DataFields { get; set; }

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x06000205 RID: 517 RVA: 0x0000A9EC File Offset: 0x00008BEC
			// (set) Token: 0x06000206 RID: 518 RVA: 0x0000AA03 File Offset: 0x00008C03
			[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
			public int ChildCount { get; set; }

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x06000207 RID: 519 RVA: 0x0000AA0C File Offset: 0x00008C0C
			// (set) Token: 0x06000208 RID: 520 RVA: 0x0000AA23 File Offset: 0x00008C23
			[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
			public MicroTorque.PsetParamNode[] Children { get; set; }
		}

		// Token: 0x02000046 RID: 70
		public class MID2501_TighteningProgramUpload_Rev1 : OpMessage
		{
			// Token: 0x06000209 RID: 521 RVA: 0x0000AA2C File Offset: 0x00008C2C
			public MID2501_TighteningProgramUpload_Rev1() : base(2501, 1)
			{
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x0600020A RID: 522 RVA: 0x0000AA40 File Offset: 0x00008C40
			// (set) Token: 0x0600020B RID: 523 RVA: 0x0000AA57 File Offset: 0x00008C57
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public int NodeType { get; set; }

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x0600020C RID: 524 RVA: 0x0000AA60 File Offset: 0x00008C60
			// (set) Token: 0x0600020D RID: 525 RVA: 0x0000AA77 File Offset: 0x00008C77
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int DataFieldCount { get; set; }

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x0600020E RID: 526 RVA: 0x0000AA80 File Offset: 0x00008C80
			// (set) Token: 0x0600020F RID: 527 RVA: 0x0000AA97 File Offset: 0x00008C97
			[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
			public MicroTorque.PsetParamData[] DataFields { get; set; }

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x06000210 RID: 528 RVA: 0x0000AAA0 File Offset: 0x00008CA0
			// (set) Token: 0x06000211 RID: 529 RVA: 0x0000AAB7 File Offset: 0x00008CB7
			[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
			public int ChildCount { get; set; }

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000212 RID: 530 RVA: 0x0000AAC0 File Offset: 0x00008CC0
			// (set) Token: 0x06000213 RID: 531 RVA: 0x0000AAD7 File Offset: 0x00008CD7
			[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
			public MicroTorque.PsetParamNode[] Children { get; set; }
		}

		// Token: 0x02000047 RID: 71
		[TypeConverter(typeof(ExpandableMtResultParamDataConverter))]
		public class ResultParamData : OpDataDescriptor
		{
			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000214 RID: 532 RVA: 0x0000AAE0 File Offset: 0x00008CE0
			// (set) Token: 0x06000215 RID: 533 RVA: 0x0000AAF7 File Offset: 0x00008CF7
			[ParseInfo(1, 5, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ResultParamIds ParameterId { get; set; }

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000216 RID: 534 RVA: 0x0000AB00 File Offset: 0x00008D00
			// (set) Token: 0x06000217 RID: 535 RVA: 0x0000AB17 File Offset: 0x00008D17
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int Length { get; set; }

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x06000218 RID: 536 RVA: 0x0000AB20 File Offset: 0x00008D20
			// (set) Token: 0x06000219 RID: 537 RVA: 0x0000AB37 File Offset: 0x00008D37
			[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamDataTypes DataType { get; set; }

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x0600021A RID: 538 RVA: 0x0000AB40 File Offset: 0x00008D40
			// (set) Token: 0x0600021B RID: 539 RVA: 0x0000AB57 File Offset: 0x00008D57
			[ParseInfo(4, 3, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamUnitTypes Unit { get; set; }

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600021C RID: 540 RVA: 0x0000AB60 File Offset: 0x00008D60
			// (set) Token: 0x0600021D RID: 541 RVA: 0x0000AB77 File Offset: 0x00008D77
			[ParseInfo(5, 4, ParseInfoAttribute.ContentType.Integer)]
			public int StepNo { get; set; }

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x0600021E RID: 542 RVA: 0x0000AB80 File Offset: 0x00008D80
			// (set) Token: 0x0600021F RID: 543 RVA: 0x0000AB97 File Offset: 0x00008D97
			[ParseInfo(6, 0, ParseInfoAttribute.ContentType.String, LengthRef = 2)]
			public string Value { get; set; }
		}

		// Token: 0x02000048 RID: 72
		[TypeConverter(typeof(ExpandableMtGraphParamDataConverter))]
		public class GraphParamData : OpDataDescriptor
		{
			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x06000221 RID: 545 RVA: 0x0000ABA8 File Offset: 0x00008DA8
			// (set) Token: 0x06000222 RID: 546 RVA: 0x0000ABBF File Offset: 0x00008DBF
			[ParseInfo(1, 5, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.GraphParamIds ParameterId { get; set; }

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x06000223 RID: 547 RVA: 0x0000ABC8 File Offset: 0x00008DC8
			// (set) Token: 0x06000224 RID: 548 RVA: 0x0000ABDF File Offset: 0x00008DDF
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int Length { get; set; }

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000225 RID: 549 RVA: 0x0000ABE8 File Offset: 0x00008DE8
			// (set) Token: 0x06000226 RID: 550 RVA: 0x0000ABFF File Offset: 0x00008DFF
			[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamDataTypes DataType { get; set; }

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000227 RID: 551 RVA: 0x0000AC08 File Offset: 0x00008E08
			// (set) Token: 0x06000228 RID: 552 RVA: 0x0000AC1F File Offset: 0x00008E1F
			[ParseInfo(4, 3, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamUnitTypes Unit { get; set; }

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000229 RID: 553 RVA: 0x0000AC28 File Offset: 0x00008E28
			// (set) Token: 0x0600022A RID: 554 RVA: 0x0000AC3F File Offset: 0x00008E3F
			[ParseInfo(5, 4, ParseInfoAttribute.ContentType.Integer)]
			public int StepNo { get; set; }

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600022B RID: 555 RVA: 0x0000AC48 File Offset: 0x00008E48
			// (set) Token: 0x0600022C RID: 556 RVA: 0x0000AC5F File Offset: 0x00008E5F
			[ParseInfo(6, 0, ParseInfoAttribute.ContentType.String, LengthRef = 2)]
			public string Value { get; set; }
		}

		// Token: 0x02000049 RID: 73
		[TypeConverter(typeof(ExpandableMtPsetParamDataConverter))]
		public class PsetParamData : OpDataDescriptor
		{
			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600022E RID: 558 RVA: 0x0000AC70 File Offset: 0x00008E70
			// (set) Token: 0x0600022F RID: 559 RVA: 0x0000AC87 File Offset: 0x00008E87
			[ParseInfo(1, 5, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.PsetParamIds ParameterId { get; set; }

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x06000230 RID: 560 RVA: 0x0000AC90 File Offset: 0x00008E90
			// (set) Token: 0x06000231 RID: 561 RVA: 0x0000ACA7 File Offset: 0x00008EA7
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int Length { get; set; }

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x06000232 RID: 562 RVA: 0x0000ACB0 File Offset: 0x00008EB0
			// (set) Token: 0x06000233 RID: 563 RVA: 0x0000ACC7 File Offset: 0x00008EC7
			[ParseInfo(3, 2, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamDataTypes DataType { get; set; }

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x06000234 RID: 564 RVA: 0x0000ACD0 File Offset: 0x00008ED0
			// (set) Token: 0x06000235 RID: 565 RVA: 0x0000ACE7 File Offset: 0x00008EE7
			[ParseInfo(4, 3, ParseInfoAttribute.ContentType.Integer)]
			public MicroTorque.ParamUnitTypes Unit { get; set; }

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000236 RID: 566 RVA: 0x0000ACF0 File Offset: 0x00008EF0
			// (set) Token: 0x06000237 RID: 567 RVA: 0x0000AD07 File Offset: 0x00008F07
			[ParseInfo(5, 4, ParseInfoAttribute.ContentType.Integer)]
			public int StepNo { get; set; }

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000238 RID: 568 RVA: 0x0000AD10 File Offset: 0x00008F10
			// (set) Token: 0x06000239 RID: 569 RVA: 0x0000AD27 File Offset: 0x00008F27
			[ParseInfo(6, 0, ParseInfoAttribute.ContentType.String, LengthRef = 2)]
			public string Value { get; set; }
		}

		// Token: 0x0200004A RID: 74
		[TypeConverter(typeof(ExpandableMtPsetParamNodeConverter))]
		public class PsetParamNode : OpDataDescriptor
		{
			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x0600023B RID: 571 RVA: 0x0000AD38 File Offset: 0x00008F38
			// (set) Token: 0x0600023C RID: 572 RVA: 0x0000AD4F File Offset: 0x00008F4F
			[ParseInfo(1, 3, ParseInfoAttribute.ContentType.Integer)]
			public int NodeType { get; set; }

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x0600023D RID: 573 RVA: 0x0000AD58 File Offset: 0x00008F58
			// (set) Token: 0x0600023E RID: 574 RVA: 0x0000AD6F File Offset: 0x00008F6F
			[ParseInfo(2, 3, ParseInfoAttribute.ContentType.Integer)]
			public int DataFieldCount { get; set; }

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x0600023F RID: 575 RVA: 0x0000AD78 File Offset: 0x00008F78
			// (set) Token: 0x06000240 RID: 576 RVA: 0x0000AD8F File Offset: 0x00008F8F
			[ParseInfo(3, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 2)]
			public MicroTorque.PsetParamData[] DataFields { get; set; }

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x06000241 RID: 577 RVA: 0x0000AD98 File Offset: 0x00008F98
			// (set) Token: 0x06000242 RID: 578 RVA: 0x0000ADAF File Offset: 0x00008FAF
			[ParseInfo(4, 2, ParseInfoAttribute.ContentType.Integer)]
			public int ChildCount { get; set; }

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x06000243 RID: 579 RVA: 0x0000ADB8 File Offset: 0x00008FB8
			// (set) Token: 0x06000244 RID: 580 RVA: 0x0000ADCF File Offset: 0x00008FCF
			[ParseInfo(5, 0, ParseInfoAttribute.ContentType.Message, RepeatCountRef = 4)]
			public MicroTorque.PsetParamNode[] Children { get; set; }
		}
	}
}
