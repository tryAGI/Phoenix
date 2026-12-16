
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AddDatasetLabelToDatasetResponseBody? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetLabel? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelection? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomProviderModelSelection? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInProviderModelSelection? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelectionDiscriminator? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentModelSelectionDiscriminatorProviderType? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionConflictError? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionConflictErrorCode? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionData? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentSessionSummary? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSessionsRequestBody? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionAnnotationData>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationData? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSessionsResponseBody? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSessionAnnotation>? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSessionAnnotation? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpanDocumentsRequestBody? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanDocumentAnnotationData>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanDocumentAnnotationData? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpanDocumentsResponseBody? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSpanDocumentAnnotation>? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSpanDocumentAnnotation? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpansRequestBody? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanAnnotationData>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationData? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateSpansResponseBody? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedSpanAnnotation>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedSpanAnnotation? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateTracesRequestBody? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceAnnotationData>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationData? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotateTracesResponseBody? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.InsertedTraceAnnotation>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InsertedTraceAnnotation? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnnotationResult? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnonymousUser? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKey? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyData? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ApiKeyUser? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AppContext? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBody? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data8? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfig? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfig? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfig? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminator? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssignAnnotationConfigToProjectResponseBodyDataDiscriminatorType? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsage? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageTokens? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AssistantMessageMetadataUsageCacheTokenDetails? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinition? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem3>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem3? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationConfigData? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContinuousAnnotationConfigData? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FreeformAnnotationConfigData? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminator? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInEvaluatorDefinitionOutputConfigDiscriminatorType? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BuiltInModelProvider? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelProvider? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OptimizationDirection? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationValue>? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CategoricalAnnotationValue? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletion? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionChoice>? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionChoice? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsage? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionMessage? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorDetail? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionErrorResponse? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessage? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionRequestMessageRole? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>>? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionTextPart>? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionTextPart? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionStreamOptions? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatCompletionUsagePromptTokensDetails? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContext? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectUIContext? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceUIContext? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionUIContext? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptUIContext? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionUIContext? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanUIContext? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContext? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorUIContext? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LlmEvaluatorUIContext? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetUIContext? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GraphQLContext? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.WebAccessContext? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubagentsContext? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminator? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatContextDiscriminatorType? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBody? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatContext>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestBodyEditPermission? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessage? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputAvailablePart? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolOutputErrorPart? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputAvailablePart? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolOutputErrorPart? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolApproval>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApproval? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatRequestCredential>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChatRequestCredential? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ChoiceScoring? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, double>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionRequestBody? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CloneDecisionResponseBody? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Decision? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptRequestBody? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ClonePromptResponseBody? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Prompt? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinition? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LanguageName? Type121 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InputMapping? Type122 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem>? Type123 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem? Type124 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminator? Type125 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorDefinitionOutputConfigDiscriminatorType? Type126 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersion? Type127 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequest? Type128 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem5>? Type129 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem5? Type130 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminator? Type131 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionRequestOutputConfigDiscriminatorType? Type132 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CodeEvaluatorVersionsResponseBody? Type133 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CodeEvaluatorVersion>? Type134 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionRequestBody? Type135 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CompactAgentSessionResponseBody? Type136 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionRequestBody? Type137 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAgentSessionResponseBody? Type138 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedAgentSession? Type139 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigData? Type140 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminator? Type141 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigDataDiscriminatorType? Type142 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBody? Type143 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data5? Type144 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminator? Type145 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateAnnotationConfigResponseBodyDataDiscriminatorType? Type146 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyRequestBody? Type147 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateApiKeyResponseBody? Type148 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedApiKey? Type149 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateChatCompletionRequestBody? Type150 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ChatCompletionRequestMessage>? Type151 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<string>>? Type152 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type153 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequest? Type154 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem4>? Type155 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem4? Type156 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminator? Type157 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateCodeEvaluatorRequestOutputConfigDiscriminatorType? Type158 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequest? Type159 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item3>? Type160 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item3? Type161 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type162 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type163 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelRequestBody? Type164 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetLabelResponseBody? Type165 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitRequestBody? Type166 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDatasetSplitResponseBody? Type167 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetSplit? Type168 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionEvaluatorRequest? Type169 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionInput? Type170 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfig? Type171 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionRequestBody? Type172 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionData? Type173 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionData? Type174 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTagData>? Type175 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTagData? Type176 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionResponseBody? Type177 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersion? Type178 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionRequestBody? Type179 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionResponseBody? Type180 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateDecisionVersionTagResponseBody? Type181 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionTag? Type182 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRequestBody? Type183 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentResponseBody? Type184 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Experiment? Type185 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunRequestBody? Type186 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBody? Type187 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateExperimentRunResponseBodyData? Type188 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateLLMEvaluatorRequest? Type189 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptInput? Type190 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CategoricalAnnotationConfigData>? Type191 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectEvaluatorRequest? Type192 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluationTarget? Type193 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectRequestBody? Type194 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateProjectResponseBody? Type195 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Project? Type196 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptRequestBody? Type197 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptData? Type198 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionData? Type199 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTagData>? Type200 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTagData? Type201 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptResponseBody? Type202 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersion? Type203 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionRequestBody? Type204 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionResponseBody? Type205 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatePromptVersionTagResponseBody? Type206 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTag? Type207 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteRequestBody? Type208 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionNoteData? Type209 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSessionNoteResponseBody? Type210 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteRequestBody? Type211 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanNoteData? Type212 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpanNoteResponseBody? Type213 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansRequestBody? Type214 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Span>? Type215 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Span? Type216 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateSpansResponseBody? Type217 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteRequestBody? Type218 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceNoteData? Type219 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateTraceNoteResponseBody? Type220 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBody? Type221 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.User? Type222 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserData? Type223 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserData? Type224 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserData? Type225 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminator? Type226 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserRequestBodyUserDiscriminatorAuthMethod? Type227 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBody? Type228 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data2? Type229 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUser? Type230 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2User? Type231 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUser? Type232 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminator? Type233 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateUserResponseBodyDataDiscriminatorAuthMethod? Type234 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersion? Type235 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreatedCodeEvaluatorVersionResponseBody? Type236 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProvider? Type237 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CustomModelProviderSdk? Type238 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataUIPart? Type239 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Dataset? Type240 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluator? Type241 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorEvaluatorType? Type242 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item>? Type243 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item? Type244 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminator? Type245 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorOutputConfigsVariant1ItemDiscriminatorType? Type246 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorResponseBody? Type247 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetEvaluatorsResponseBody? Type248 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetEvaluator>? Type249 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExample? Type250 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetExampleSource? Type251 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetVersion? Type252 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DatasetWithExampleCount? Type253 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceOption? Type254 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionChoiceQuestion? Type255 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionChoiceOption>? Type256 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecision? Type257 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector2? Type258 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionSelector? Type259 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestDecisionVersionSelector? Type260 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminator? Type261 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDecisionSelectorDiscriminatorType? Type262 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinition? Type263 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem6>? Type264 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem6? Type265 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminator? Type266 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionEvaluatorDefinitionOutputConfigDiscriminatorType? Type267 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionJsonState? Type268 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabel? Type269 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelData? Type270 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelResponseBody? Type271 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionLabelsResponseBody? Type272 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionLabel>? Type273 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateCriteria? Type274 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionPredicateQuestion? Type275 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleLevel? Type276 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScaleQuestion? Type277 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionScaleLevel>? Type278 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Questions? Type279 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PredicateScoring? Type280 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ScaleScoring? Type281 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminator? Type282 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionScoringConfigQuestionsDiscriminatorType? Type283 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionTextState? Type284 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateFormat? Type285 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State? Type286 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminator? Type287 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionStateDiscriminatorType? Type288 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem>? Type289 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem? Type290 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminator? Type291 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionQuestionDiscriminatorType? Type292 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.State2? Type293 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminator? Type294 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataStateDiscriminatorType? Type295 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.QuestionsItem2>? Type296 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.QuestionsItem2? Type297 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminator? Type298 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DecisionVersionDataQuestionDiscriminatorType? Type299 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBody? Type300 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data6? Type301 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminator? Type302 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteAnnotationConfigResponseBodyDataDiscriminatorType? Type303 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionsRequestBody? Type304 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRequestedPart? Type305 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? Type306 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.ToolApprovalRequested, global::Phoenix.ToolApprovalResponded>? Type307 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequested? Type308 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalResponded? Type309 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolApprovalRespondedPart? Type310 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolInputAvailablePart? Type311 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DynamicToolOutputDeniedPart? Type312 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBody? Type313 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data3? Type314 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorDefinition? Type315 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminator? Type316 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionResponseBodyDataDiscriminatorType? Type317 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBody? Type318 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem2>? Type319 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem2? Type320 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminator? Type321 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.EvaluatorDefinitionsResponseBodyDataItemDiscriminatorType? Type322 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentEvaluationResult? Type323 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentRun? Type324 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ExperimentTag? Type325 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.FileUIPart? Type326 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAgentSessionResponseBody? Type327 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAllUserApiKeysResponseBody? Type328 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.UserApiKey>? Type329 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UserApiKey? Type330 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBody? Type331 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data4? Type332 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminator? Type333 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigResponseBodyDataDiscriminatorType? Type334 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBody? Type335 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem3>? Type336 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem3? Type337 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminator? Type338 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type339 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetApiKeysResponseBody? Type340 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ApiKey>? Type341 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetCustomModelProvidersResponseBody? Type342 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.CustomModelProvider>? Type343 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelResponseBody? Type344 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetLabelsResponseBody? Type345 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetLabel>? Type346 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDatasetResponseBody? Type347 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionLabelsResponseBody? Type348 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionResponseBody? Type349 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionResponseBody? Type350 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionTagsResponseBody? Type351 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersionTag>? Type352 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionVersionsResponseBody? Type353 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DecisionVersion>? Type354 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetDecisionsResponseBody? Type355 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Decision>? Type356 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetExperimentResponseBody? Type357 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteEvaluationsResponseBody? Type358 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentEvaluation>? Type359 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentEvaluation? Type360 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetIncompleteExperimentRunsResponseBody? Type361 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.IncompleteExperimentRun>? Type362 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.IncompleteExperimentRun? Type363 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersResponseBody? Type364 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.BuiltInModelProvider>? Type365 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBody? Type366 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem4>? Type367 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem4? Type368 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type369 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type370 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectResponseBody? Type371 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectWithCost? Type372 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetProjectsResponseBody? Type373 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProjectWithCost>? Type374 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptResponseBody? Type375 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionTagsResponseBody? Type376 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersionTag>? Type377 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptVersionsResponseBody? Type378 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptVersion>? Type379 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetPromptsResponseBody? Type380 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Prompt>? Type381 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionResponseBody? Type382 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionData? Type383 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSessionsResponseBody? Type384 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionData>? Type385 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpanResponseBody? Type386 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetTracesResponseBody? Type387 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceData>? Type388 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceData? Type389 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBody? Type390 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem>? Type391 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem? Type392 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminator? Type393 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetUsersResponseBodyDataItemDiscriminatorAuthMethod? Type394 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBody? Type395 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data? Type396 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminator? Type397 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetViewerResponseBodyDataDiscriminatorAuthMethod? Type398 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.HTTPValidationError? Type399 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ValidationError>? Type400 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ValidationError? Type401 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<int>? Type402 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type403 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserRole? Type404 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LDAPUserDataRole? Type405 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPrompt? Type406 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Selector? Type407 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionSelector? Type408 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LatestPromptVersionSelector? Type409 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminator? Type410 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LLMEvaluatorPromptSelectorDiscriminatorType? Type411 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMessageMetadata? Type412 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TurnTraceContext? Type413 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessage? Type414 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyAssistantMetadataUIMessageRole? Type415 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPart? Type416 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPart? Type417 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolInputStreamingPart? Type418 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolInputAvailablePart? Type419 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputAvailablePart? Type420 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesToolOutputErrorPart? Type421 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRequestedPart? Type422 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolApprovalRespondedPart? Type423 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolOutputDeniedPart? Type424 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolInputStreamingPart? Type425 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputAvailablePart? Type426 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAiUiVercelAiRequestTypesDynamicToolOutputErrorPart? Type427 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceUrlUIPart? Type428 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SourceDocumentUIPart? Type429 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.StepStartUIPart? Type430 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessage? Type431 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.LegacyAssistantMetadataUIMessage>? Type432 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRegenerateMessageEditPermission? Type433 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequest? Type434 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessage? Type435 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminator? Type436 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatRequestDiscriminatorTrigger? Type437 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LegacyChatSubmitMessageEditPermission? Type438 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionMessagesResponseBody? Type439 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PhoenixUIMessage>? Type440 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListAgentSessionsResponseBody? Type441 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AgentSessionSummary>? Type442 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesData? Type443 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetExample>? Type444 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetExamplesResponseBody? Type445 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetLabelsForDatasetResponseBody? Type446 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetSplitsResponseBody? Type447 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetSplit>? Type448 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetVersionsResponseBody? Type449 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DatasetVersion>? Type450 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListDatasetsResponseBody? Type451 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Dataset>? Type452 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentRunsResponseBody? Type453 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentRun>? Type454 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentTagsResponseBody? Type455 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ExperimentTag>? Type456 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListExperimentsResponseBody? Type457 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.Experiment>? Type458 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserRole? Type459 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.LocalUserDataRole? Type460 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadata? Type461 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixVariant1? Type462 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixAssistantMessageMetadata? Type463 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadata? Type464 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1Discriminator? Type465 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.MessageMetadataPhoenixVariant1DiscriminatorType? Type466 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PydanticAIMessageMetadata? Type467 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserRole? Type468 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OAuth2UserDataRole? Type469 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpAnyValue? Type470 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpArrayValue? Type471 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<double?, global::Phoenix.OtlpDoubleValue?, string>? Type472 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpDoubleValue? Type473 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<int?, string>? Type474 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpAnyValue>? Type475 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpEvent? Type476 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpKeyValue>? Type477 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKeyValue? Type478 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<long?, string>? Type479 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type480 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpKind? Type481 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpan? Type482 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpEvent>? Type483 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<global::Phoenix.OtlpKind?, int?>? Type484 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpStatus? Type485 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OtlpSpansResponseBody? Type486 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OtlpSpan>? Type487 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionRequestBody? Type488 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchAgentSessionResponseBody? Type489 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequest? Type490 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsItem2>? Type491 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsItem2? Type492 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminator? Type493 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchCodeEvaluatorRequestOutputConfigDiscriminatorType? Type494 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequest? Type495 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OutputConfigsVariant1Item2>? Type496 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OutputConfigsVariant1Item2? Type497 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminator? Type498 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDatasetEvaluatorRequestOutputConfigsVariant1ItemDiscriminatorType? Type499 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionEvaluatorRequest? Type500 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionLabelRequestBody? Type501 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionRequestBody? Type502 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchDecisionResponseBody? Type503 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchLLMEvaluatorRequest? Type504 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchProjectEvaluatorRequest? Type505 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptRequestBody? Type506 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchPromptResponseBody? Type507 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUIMessageRole? Type508 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesToolInputStreamingPart? Type509 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixDbTypesDataStreamProtocolRequestTypesDynamicToolInputStreamingPart? Type510 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UIContexts? Type511 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixUserMessageMetadataEditPermission? Type512 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundBuiltinModelUIContext? Type513 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundCustomProviderModelUIContext? Type514 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContext? Type515 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorTaskUIContextEvaluatorKind? Type516 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContext? Type517 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundEvaluatorUIContextKind? Type518 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundExperimentScaffoldUIContext? Type519 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContext? Type520 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ModelVariant1? Type521 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1Discriminator? Type522 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextModelVariant1DiscriminatorType? Type523 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TaskVariant1? Type524 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundPromptTaskUIContext? Type525 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1Discriminator? Type526 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundInstanceUIContextTaskVariant1DiscriminatorKind? Type527 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PlaygroundUIContextTaskKind? Type528 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundInstanceUIContext>? Type529 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PlaygroundEvaluatorUIContext>? Type530 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectCost? Type531 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectCostBreakdown? Type532 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProjectCostDetail>? Type533 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectCostDetail? Type534 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluator? Type535 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorEvaluatorType? Type536 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorResponseBody? Type537 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectEvaluatorsResponseBody? Type538 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProjectEvaluator>? Type539 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProjectRetentionPolicyData? Type540 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParameters? Type541 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContent? Type542 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfig? Type543 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Thinking? Type544 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigDisabled? Type545 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabled? Type546 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptive? Type547 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminator? Type548 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicInvocationParametersContentThinkingDiscriminatorType? Type549 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicOutputConfigEffort? Type550 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigAdaptiveDisplay? Type551 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAnthropicThinkingConfigEnabledDisplay? Type552 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParameters? Type553 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAwsInvocationParametersContent? Type554 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParameters? Type555 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContent? Type556 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptAzureOpenAIInvocationParametersContentReasoningEffort? Type557 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParameters? Type558 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContent? Type559 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptCerebrasInvocationParametersContentReasoningEffort? Type560 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptChatTemplate? Type561 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.PromptMessage>? Type562 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessage? Type563 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParameters? Type564 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContent? Type565 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptDeepSeekInvocationParametersContentReasoningEffort? Type566 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParameters? Type567 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContent? Type568 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptFireworksInvocationParametersContentReasoningEffort? Type569 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParameters? Type570 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleInvocationParametersContent? Type571 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfig? Type572 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGoogleThinkingConfigThinkingLevel? Type573 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParameters? Type574 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContent? Type575 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptGroqInvocationParametersContentReasoningEffort? Type576 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageRole? Type577 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>>? Type578 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ContentVariant2Item>? Type579 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ContentVariant2Item? Type580 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextContentPart? Type581 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPart? Type582 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolResultContentPart? Type583 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminator? Type584 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMessageContentVariant2ItemDiscriminatorType? Type585 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParameters? Type586 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContent? Type587 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMetaInvocationParametersContentReasoningEffort? Type588 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParameters? Type589 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContent? Type590 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptMoonshotInvocationParametersContentReasoningEffort? Type591 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParameters? Type592 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContent? Type593 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOllamaInvocationParametersContentReasoningEffort? Type594 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParameters? Type595 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContent? Type596 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptOpenAIInvocationParametersContentReasoningEffort? Type597 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParameters? Type598 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContent? Type599 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptPerplexityInvocationParametersContentReasoningEffort? Type600 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchema? Type601 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptResponseFormatJSONSchemaDefinition? Type602 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptStringTemplate? Type603 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTemplateType? Type604 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParameters? Type605 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContent? Type606 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTogetherInvocationParametersContentReasoningEffort? Type607 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceNone? Type608 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceOneOrMore? Type609 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceSpecificFunctionTool? Type610 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolChoiceZeroOrMore? Type611 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunction? Type612 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolFunctionDefinition? Type613 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolRaw? Type614 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptTools? Type615 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ToolsItem>? Type616 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolsItem? Type617 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminator? Type618 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolDiscriminatorType? Type619 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolChoice? Type620 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminator? Type621 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptToolsToolChoiceDiscriminatorType? Type622 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template? Type623 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminator? Type624 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionTemplateDiscriminatorType? Type625 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters? Type626 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParameters? Type627 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParameters? Type628 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminator? Type629 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionInvocationParametersDiscriminatorType? Type630 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant1? Type631 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1Discriminator? Type632 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionResponseFormatVariant1DiscriminatorType? Type633 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Template2? Type634 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminator? Type635 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataTemplateDiscriminatorType? Type636 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.InvocationParameters2? Type637 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminator? Type638 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataInvocationParametersDiscriminatorType? Type639 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseFormatVariant12? Type640 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1Discriminator? Type641 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptVersionDataResponseFormatVariant1DiscriminatorType? Type642 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContent? Type643 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptXAIInvocationParametersContentReasoningEffort? Type644 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContent? Type645 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PromptZAIInvocationParametersContentReasoningEffort? Type646 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ReasoningUIPartState? Type647 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ResponseBodyUpsertOrDeleteSecretsResult? Type648 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsResult? Type649 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfig? Type650 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SandboxConfigsResponseBody? Type651 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SandboxConfig>? Type652 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SecretKeyValue? Type653 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotation? Type654 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationSource? Type655 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationAnnotatorKind? Type656 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationDataAnnotatorKind? Type657 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionAnnotationsResponseBody? Type658 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionAnnotation>? Type659 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SessionTraceData>? Type660 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionTraceData? Type661 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsForDatasetResponseBody? Type662 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDatasetLabelsRequestBody? Type663 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetDecisionLabelsRequestBody? Type664 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagRequestBody? Type665 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetExperimentTagResponseBody? Type666 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsRequestBody? Type667 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBody? Type668 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.DataItem5>? Type669 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DataItem5? Type670 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminator? Type671 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectAnnotationConfigsResponseBodyDataItemDiscriminatorType? Type672 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyRequestBody? Type673 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SetProjectRetentionPolicyResponseBody? Type674 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanContext? Type675 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanEvent>? Type676 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanEvent? Type677 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotation? Type678 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationSource? Type679 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationAnnotatorKind? Type680 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationDataAnnotatorKind? Type681 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanAnnotationsResponseBody? Type682 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SpanAnnotation>? Type683 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanDocumentAnnotationDataAnnotatorKind? Type684 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpansResponseBody? Type685 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsRequestBody? Type686 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolApprovalsResponseBody? Type687 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsRequestBody? Type688 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SubmitAgentSessionToolOutputsResponseBody? Type689 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TextUIPartState? Type690 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallFunction? Type691 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminator? Type692 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ToolCallContentPartToolCallDiscriminatorType? Type693 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<bool?, int?, double?, string, object, global::System.Collections.Generic.IList<object>>? Type694 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotation? Type695 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationSource? Type696 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationAnnotatorKind? Type697 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationDataAnnotatorKind? Type698 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceAnnotationsResponseBody? Type699 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceAnnotation>? Type700 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.TraceSpanData>? Type701 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TraceSpanData? Type702 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesData? Type703 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesRequestBody? Type704 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TransferTracesResponseBody? Type705 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBody? Type706 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.Data7? Type707 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminator? Type708 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateAnnotationConfigResponseBodyDataDiscriminatorType? Type709 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelRequestBody? Type710 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetLabelResponseBody? Type711 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitRequestBody? Type712 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateDatasetSplitResponseBody? Type713 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentRequestBody? Type714 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateExperimentResponseBody? Type715 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectRequestBody? Type716 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpdateProjectResponseBody? Type717 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetData? Type718 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetResponseBody? Type719 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBody? Type720 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationRequestBodyAnnotatorKind? Type721 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBody? Type722 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertExperimentEvaluationResponseBodyData? Type723 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UpsertOrDeleteSecretsRequest? Type724 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.SecretKeyValue>? Type725 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.AnyOf<string, int?>>? Type726 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, int?>? Type727 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorChunk? Type728 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AgentErrorData? Type729 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.BindingCounts? Type730 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadata? Type731 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallCallbackProviderMetadataToolExecutionEnvironment? Type732 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadata? Type733 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PhoenixToolCallProviderMetadataToolExecutionEnvironment? Type734 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemDetail? Type735 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>? Type736 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ProblemFieldError? Type737 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SessionSummaryChunk? Type738 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedChunk? Type739 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.TranscriptPersistedData? Type740 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest? Type741 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequestAction? Type742 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>?>? Type743 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OneOf<string, global::System.Collections.Generic.IList<string>>? Type744 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.UploadDatasetRequest2? Type745 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type746 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequest? Type747 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminator? Type748 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.CreateEvaluatorRequestDiscriminatorType? Type749 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequest? Type750 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminator? Type751 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.PatchEvaluatorRequestDiscriminatorType? Type752 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSpanAnnotationsAnnotatorKind? Type753 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteTraceAnnotationsAnnotatorKind? Type754 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.DeleteSessionAnnotationsAnnotatorKind? Type755 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetEvaluatorsType? Type756 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesSort? Type757 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectTracesOrder? Type758 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchSort? Type759 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.SpanSearchOrder? Type760 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansSort? Type761 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetSpansOrder? Type762 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.GetModelProvidersModelType? Type763 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.ListProjectSessionsOrder? Type764 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionAnnotationData>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSessionAnnotation>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanDocumentAnnotationData>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSpanDocumentAnnotation>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanAnnotationData>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedSpanAnnotation>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceAnnotationData>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.InsertedTraceAnnotation>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem3>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationValue>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionChoice>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<global::Phoenix.ChatCompletionTextPart>>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionTextPart>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatContext>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ToolApproval>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatRequestCredential>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem5>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CodeEvaluatorVersion>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ChatCompletionRequestMessage>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<string>>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem4>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item3>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTagData>? ListType24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CategoricalAnnotationConfigData>? ListType25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersionTagData>? ListType26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Span>? ListType27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item>? ListType28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetEvaluator>? ListType29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionChoiceOption>? ListType30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem6>? ListType31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionLabel>? ListType32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionScaleLevel>? ListType33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.QuestionsItem>? ListType34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.QuestionsItem2>? ListType35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem2>? ListType36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.UserApiKey>? ListType37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem3>? ListType38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ApiKey>? ListType39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.CustomModelProvider>? ListType40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetLabel>? ListType41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersionTag>? ListType42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DecisionVersion>? ListType43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Decision>? ListType44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.IncompleteExperimentEvaluation>? ListType45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.IncompleteExperimentRun>? ListType46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.BuiltInModelProvider>? ListType47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem4>? ListType48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProjectWithCost>? ListType49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersionTag>? ListType50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptVersion>? ListType51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Prompt>? ListType52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionData>? ListType53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceData>? ListType54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem>? ListType55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ValidationError>? ListType56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<int>? ListType57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.LegacyAssistantMetadataUIMessage>? ListType58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PhoenixUIMessage>? ListType59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.AgentSessionSummary>? ListType60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetExample>? ListType61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetSplit>? ListType62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DatasetVersion>? ListType63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Dataset>? ListType64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ExperimentRun>? ListType65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ExperimentTag>? ListType66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.Experiment>? ListType67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpAnyValue>? ListType68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpKeyValue>? ListType69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpEvent>? ListType70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OtlpSpan>? ListType71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsItem2>? ListType72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OutputConfigsVariant1Item2>? ListType73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PlaygroundInstanceUIContext>? ListType74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PlaygroundEvaluatorUIContext>? ListType75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProjectCostDetail>? ListType76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProjectEvaluator>? ListType77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.PromptMessage>? ListType78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<string, global::System.Collections.Generic.List<global::Phoenix.ContentVariant2Item>>? ListType79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ContentVariant2Item>? ListType80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ToolsItem>? ListType81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SandboxConfig>? ListType82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionAnnotation>? ListType83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SessionTraceData>? ListType84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.DataItem5>? ListType85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanEvent>? ListType86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SpanAnnotation>? ListType87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.AnyOf<bool?, int?, double?, string, object, global::System.Collections.Generic.List<object>>? ListType88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceAnnotation>? ListType89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.TraceSpanData>? ListType90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.SecretKeyValue>? ListType91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.AnyOf<string, int?>>? ListType92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.ProblemFieldError>? ListType93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Phoenix.OneOf<string, global::System.Collections.Generic.List<string>>?>? ListType94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Phoenix.OneOf<string, global::System.Collections.Generic.List<string>>? ListType95 { get; set; }
    }
}