
#nullable enable

namespace Phoenix
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ProblemDetail
    {
        /// <summary>
        /// urn:phoenix:problem:&lt;code&gt;, e.g. urn:phoenix:problem:conflict.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// A fixed title for `code`, e.g. 'Already exists'.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int Status { get; set; }

        /// <summary>
        /// What went wrong and, where possible, how to fix it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("detail")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Detail { get; set; }

        /// <summary>
        /// Stable machine-readable code: validation_error, invalid_argument, not_found, already_exists, conflict, forbidden, insufficient_storage, or error. A future code is additive; treat one you don't recognize by `status`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Code { get; set; }

        /// <summary>
        /// A finer condition under `code`, e.g. still_bound or version_mismatch. New reasons may appear; treat one you don't recognize by `code`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reason")]
        public string? Reason { get; set; }

        /// <summary>
        /// Every invalid input, for validation_error.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("errors")]
        public global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>? Errors { get; set; }

        /// <summary>
        /// For already_exists: the GlobalID of the resource that holds the name.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("existing_id")]
        public string? ExistingId { get; set; }

        /// <summary>
        /// For version_mismatch: the GlobalID of the version actually current, or null when the evaluator has none yet. Re-read the evaluator and reconcile before retrying; don't replace the expected version blindly.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current_version_id")]
        public string? CurrentVersionId { get; set; }

        /// <summary>
        /// For still_bound: how many project and dataset bindings still refuse the delete.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("binding_counts")]
        public global::Phoenix.BindingCounts? BindingCounts { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemDetail" /> class.
        /// </summary>
        /// <param name="type">
        /// urn:phoenix:problem:&lt;code&gt;, e.g. urn:phoenix:problem:conflict.
        /// </param>
        /// <param name="title">
        /// A fixed title for `code`, e.g. 'Already exists'.
        /// </param>
        /// <param name="status"></param>
        /// <param name="detail">
        /// What went wrong and, where possible, how to fix it.
        /// </param>
        /// <param name="code">
        /// Stable machine-readable code: validation_error, invalid_argument, not_found, already_exists, conflict, forbidden, insufficient_storage, or error. A future code is additive; treat one you don't recognize by `status`.
        /// </param>
        /// <param name="reason">
        /// A finer condition under `code`, e.g. still_bound or version_mismatch. New reasons may appear; treat one you don't recognize by `code`.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="errors">
        /// Every invalid input, for validation_error.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="existingId">
        /// For already_exists: the GlobalID of the resource that holds the name.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="currentVersionId">
        /// For version_mismatch: the GlobalID of the version actually current, or null when the evaluator has none yet. Re-read the evaluator and reconcile before retrying; don't replace the expected version blindly.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
        /// <param name="bindingCounts">
        /// For still_bound: how many project and dataset bindings still refuse the delete.<br/>
        /// Default Value: openapi-json-null-sentinel-value-2BF93600-0FE4-4250-987A-E5DDB203E464
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProblemDetail(
            string type,
            string title,
            int status,
            string detail,
            string code,
            string? reason,
            global::System.Collections.Generic.IList<global::Phoenix.ProblemFieldError>? errors,
            string? existingId,
            string? currentVersionId,
            global::Phoenix.BindingCounts? bindingCounts)
        {
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.Title = title ?? throw new global::System.ArgumentNullException(nameof(title));
            this.Status = status;
            this.Detail = detail ?? throw new global::System.ArgumentNullException(nameof(detail));
            this.Code = code ?? throw new global::System.ArgumentNullException(nameof(code));
            this.Reason = reason;
            this.Errors = errors;
            this.ExistingId = existingId;
            this.CurrentVersionId = currentVersionId;
            this.BindingCounts = bindingCounts;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProblemDetail" /> class.
        /// </summary>
        public ProblemDetail()
        {
        }

    }
}