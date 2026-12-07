-- SLI baseline: schema only; no customer records.
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BLOCK](
	[BlockID] [int] IDENTITY(1,1) NOT NULL,
	[IdNipple] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdParentNipple] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[COMPONENTS](
	[ComponentID] [int] IDENTITY(1,1) NOT NULL,
	[ComponentName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ComponentDesc] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineryID] [int] NULL,
	[ComponentStatus] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[DangerLevel] [int] NULL,
	[ProgrammedRFID] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CONFIG](
	[TimeOutLogOut] [int] NULL,
	[LogStatus] [bit] NULL,
	[LogPath] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgLvl1] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgLvl2] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgLvl3] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgLvl4] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgLvl5] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Company] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[LanguageUsed] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MsgDefault] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[TimeOutModule] [int] NULL,
	[NivMsgSecurite] [int] NULL,
	[TransfertAllData] [bit] NULL,
	[GreaseUnity] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CONFIG_PLANNING](
	[Quotidiennement] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Hebdo] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[DeuxHebdo] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Mensuel_Annuel] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[WeekMensuel_Annuel] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdConfigPlanning] [int] IDENTITY(1,1) NOT NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DATE_MODIF](
	[DateModifString] [datetime] NULL,
	[DateModifArborescence] [datetime] NULL,
	[DateModifGraisseurs] [datetime] NULL,
	[IDDateModif] [int] NOT NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DEBUG](
	[IdFct] [int] IDENTITY(1,1) NOT NULL,
	[DebugMode] [bit] NULL,
	[Path] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ERROR_MSG](
	[IdError] [int] IDENTITY(1,1) NOT NULL,
	[ErrorMsg] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GREASE_TYPE](
	[GreaseTypeID] [int] IDENTITY(1,1) NOT NULL,
	[GreaseName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[DensityGrease] [decimal](18, 2) NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GROUP_TRANSPONDERS](
	[Nom] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ListeNumMachine] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NumLubrifiant] [int] NULL,
	[NumNipple] [int] NULL,
	[NumGroupTransponder] [int] IDENTITY(1,1) NOT NULL,
	[EtatMachine] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[GROUPES](
	[GroupeID] [int] IDENTITY(1,1) NOT NULL,
	[GroupeName] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY](
	[IdHistory] [int] IDENTITY(1,1) NOT NULL,
	[RFID] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[LubrifiantDate] [datetime] NULL,
	[Type] [int] NULL,
	[QtyInjected] [decimal](18, 2) NULL,
	[PressMeasured] [decimal](18, 2) NULL,
	[QtyRef] [decimal](18, 2) NULL,
	[PressRef] [decimal](18, 2) NULL,
	[IdNipple] [int] NULL,
	[DureeGraissage] [int] NULL,
	[IdError] [int] NULL,
	[CommentError] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PlannedDate] [datetime] NULL,
	[StatutMach] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdComp] [int] NULL,
	[IdLub] [int] NULL,
	[IdReport] [int] NULL,
	[NbrConnect] [int] NULL,
	[TolGraisse] [int] NULL,
	[TolPression] [decimal](18, 2) NULL,
	[Remarque] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NomGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Frequence] [int] NULL,
	[Anomalie] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyFuite] [decimal](18, 2) NULL,
	[QtyBouchon] [decimal](18, 2) NULL,
	[LubricatorName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdMach] [int] NULL,
	[NumSerieModule] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_CALIBRATION](
	[IdCalibHistory] [int] IDENTITY(1,1) NOT NULL,
	[DateCalib] [datetime] NULL,
	[DureeCalib] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [int] NULL,
	[Volume] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PressNullADC] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PressRefADC] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PressRef] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdRaportCalib] [int] NULL,
	[NumSerieModule] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_LUBRICATOR](
	[IdHistLubricator] [int] IDENTITY(1,1) NOT NULL,
	[Rfid] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NomGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Changement] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdReport] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_REPORT](
	[IdReport] [int] IDENTITY(1,1) NOT NULL,
	[DateReport] [datetime] NULL,
	[IdReportHistory] [int] NULL,
	[NbrTotPoint] [int] NULL,
	[NomPlanification] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_REPORT_COMMENT](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IdReport] [int] NULL,
	[Remarque] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_SEARCH](
	[IdHist] [int] IDENTITY(1,1) NOT NULL,
	[SearchText] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[SearchDate] [datetime] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HISTORY_SEND_DATA](
	[IdSendData] [int] IDENTITY(1,1) NOT NULL,
	[NumSerieModule] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdTagSend] [int] NULL,
	[IdPlanning] [int] NULL,
	[NomGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NomPlanification] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[INDEX_TRANSPONDER_AGENDA](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[IdTransponder] [int] NULL,
	[IdPeriod] [int] NULL,
	[LastAgendaDate] [datetime] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LANGUAGES](
	[LanguageID] [int] IDENTITY(1,1) NOT NULL,
	[LanguageName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ID] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LOG](
	[LogID] [int] IDENTITY(1,1) NOT NULL,
	[LogDate] [datetime] NULL,
	[LogFunction] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[UserLog] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LUBRICANTS](
	[LubricantID] [int] IDENTITY(1,1) NOT NULL,
	[LubricantName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[LubricantStatus] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[LubricantDensity] [decimal](18, 2) NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LUBRICATOR](
	[IdLubricator] [int] IDENTITY(1,1) NOT NULL,
	[LubricatorName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[RFID] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MACHINERY](
	[MachineID] [int] IDENTITY(1,1) NOT NULL,
	[MachineNumber] [int] NULL,
	[MachineName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineDesc] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineStatut] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ProgrammedRFID] [int] NULL,
	[DangerLevel] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[MODULE](
	[IdModule] [int] IDENTITY(1,1) NOT NULL,
	[ModuleName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdLubrifiant] [int] NULL,
	[RefNipple] [int] NULL,
	[Statut] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NumSerie] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IncremGrease] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[P0ref] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PMAXref] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PMAX] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[DateLastTransfert] [datetime] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NIPPLES](
	[NumNipple] [int] IDENTITY(1,1) NOT NULL,
	[ImgPath] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PERIODICITY](
	[IdPeriodicity] [int] IDENTITY(1,1) NOT NULL,
	[TypePeriodicity] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[StartPeriodicity] [datetime] NULL,
	[Unlimited] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[FinishAfter] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[FinishAt] [datetime] NULL,
	[HebdoWeekNumber] [int] NULL,
	[OtherType] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportGraphAnomalie](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Fuite] [int] NULL,
	[Bouchon] [int] NULL,
	[GraissHorsTournee] [int] NULL,
	[GraissIncomp] [int] NULL,
	[AbsenceTag] [int] NULL,
	[PeuGraisse] [int] NULL,
	[TropGraisse] [int] NULL,
	[GraisseVide] [int] NULL,
	[TagRfidInconnu] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportGraphEff](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Eff] [int] NULL,
	[NonEff] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportTabAnomalie](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineEquip] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[CompGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Anomalie] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Raison] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ActionCorr] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyReelInj] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyNominale] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportTabEff](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineEquip] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[CompGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyTotInj] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyReelInj] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyNominale] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PressMax] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Duree] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportTabGraisseur](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Identifiant] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NomGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportTabNonEff](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineEquip] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[CompGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Raison] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ActionCorr] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyNominale] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PressNominale] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RapportTabTagProg](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[LigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineEquip] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[CompGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[RFID] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[CodeErr] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Err] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NomGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[REPORT_MANU_HISTORY](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ReportRef] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[DateGenerate] [datetime] NULL,
	[ListIdEff] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ListIdNonEff] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ListIdTemp] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ReportView](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[IdGraisseur] [int] NULL,
	[LigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[MachineEquipement] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ComposantGraisseur] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Raison] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Action] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[QtyGraisse] [decimal](18, 2) NULL,
	[Pression] [decimal](18, 2) NULL,
	[NomLubrifiant] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[EtatLigneSection] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Commentaire] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[RFID](
	[RFID] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SCHEDULES](
	[PlanningID] [int] IDENTITY(1,1) NOT NULL,
	[PlannedDate] [datetime] NULL,
	[PerformedDate] [datetime] NULL,
	[SchedulesName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[GroupTransponderID] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IdPeriodicity] [int] NULL,
	[TypePlanning] [int] NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TRANSPONDERS](
	[TransponderID] [int] IDENTITY(1,1) NOT NULL,
	[DrawingNumber] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[NippleRef] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[TransponderName] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[PointType] [int] NULL,
	[GreaseQuantity] [decimal](18, 2) NULL,
	[GreaseUnit] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Interval] [int] NULL,
	[IntervalUnit] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[IntervalTolerance] [int] NULL,
	[FirstFilling] [decimal](18, 2) NULL,
	[Comment] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[RefPressure] [decimal](18, 2) NULL,
	[RealPressure] [decimal](18, 2) NULL,
	[CreationDate] [datetime] NULL,
	[LubricantsID] [int] NULL,
	[RoadsID] [int] NULL,
	[RFID] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[ComponentID] [int] NULL,
	[MachineStatus] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[LastLubricationDate] [datetime] NULL,
	[Categorie] [int] NULL,
	[GreaseTolerance] [int] NULL,
	[PressureTolerance] [decimal](18, 2) NULL,
	[ProgrammedRFID] [int] NULL,
	[AnomalieFuite] [int] NULL,
	[AnomalieBouchon] [int] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USER_RIGHT](
	[UserRightID] [int] IDENTITY(1,1) NOT NULL,
	[GroupesID] [int] NULL,
	[MachConsult] [bit] NULL,
	[MachAjout] [bit] NULL,
	[MachSuppr] [bit] NULL,
	[MachModif] [bit] NULL,
	[CompConsult] [bit] NULL,
	[CompAjout] [bit] NULL,
	[CompSuppr] [bit] NULL,
	[CompModif] [bit] NULL,
	[GroupeConsult] [bit] NULL,
	[GroupeAjout] [bit] NULL,
	[GroupeSuppr] [bit] NULL,
	[GroupeModif] [bit] NULL,
	[NippleConsult] [bit] NULL,
	[NippleAjout] [bit] NULL,
	[NippleSuppr] [bit] NULL,
	[NippleModif] [bit] NULL,
	[ConfigSite] [bit] NULL,
	[Import] [bit] NULL,
	[Export] [bit] NULL,
	[Backup] [bit] NULL,
	[Restore] [bit] NULL,
	[AdminPassword] [bit] NULL,
	[PlanConsult] [bit] NULL,
	[PlanAjout] [bit] NULL,
	[PlanSuppr] [bit] NULL,
	[PlanModif] [bit] NULL,
	[RappConsult] [bit] NULL,
	[ModLoadData] [bit] NULL,
	[ModTranfert] [bit] NULL,
	[ModCalib] [bit] NULL,
	[ModSynch] [bit] NULL,
	[ModDelTag] [bit] NULL,
	[ModBootLoader] [bit] NULL
) ON [PRIMARY]

GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[USERS](
	[Login] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Password] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[Status] [varchar](255) COLLATE Latin1_General_CI_AS NULL,
	[GroupesID] [int] NULL,
	[UserID] [int] IDENTITY(1,1) NOT NULL,
	[UserName] [varchar](255) COLLATE Latin1_General_CI_AS NULL
) ON [PRIMARY]

GO
