/**
 * A Template defines how a Verdocs signing flow will be performed, including attachments, signing fields, and
 * recipients.
 *
 * @module
 */

import type {TBasicResponse, TSortTemplateBy, TTemplateSender, TTemplateVisibility} from '../BaseTypes';
import type {IRole, ITemplate, ITemplateField} from '../Models';
import type {IDataContract, ITemplateAnalysis, ITemplateFeedbackRequest} from './Types';
import type {ICreateFieldFromTextTag} from '../Envelopes/Types';
import {VerdocsEndpoint} from '../VerdocsEndpoint';

export type ITemplateSortBy = 'created_at' | 'updated_at' | 'name' | 'last_used_at' | 'counter' | 'star_counter';

export type TTemplateVisibilityFilter = 'private_shared' | 'private' | 'shared' | 'public';

export interface IGetTemplatesParams {
  /** List only those templates whose names, descriptions, etc contain this search term. */
  q?: string;
  /** List only those templates with at least one "star". */
  is_starred?: boolean;
  /** List only those templates created by the caller. */
  is_creator?: boolean;
  /** Visibility status of templates to include. private_shared is the default (private + shared) */
  visibility?: TTemplateVisibilityFilter;
  /** Sort order */
  sort_by?: TSortTemplateBy;
  /** Set to true or false to control the sort order. Omit this field to sort dates descending, names ascending. */
  ascending?: boolean;
  /** Number of rows to retrieve. Defaults to 10. */
  rows?: number;
  /** Page to retrieve (0-based). Defaults to 0. */
  page?: number;
}

/**
 * Get all templates accessible by the caller, with optional filters.
 *
 * ```typescript
 * import {getTemplates} from '@verdocs/js-sdk/Templates';
 *
 * await getTemplates(VerdocsEndpoint.getDefault());
 * await getTemplates(VerdocsEndpoint.getDefault(), { is_starred: true });
 * await getTemplates(VerdocsEndpoint.getDefault(), { is_creator: true });
 * await getTemplates(VerdocsEndpoint.getDefault(), { sort_by: 'star_counter' });
 * ```
 *
 * @group Templates
 * @api GET /v2/templates Get Templates
 * @apiQuery string q? Find templates whose names/descriptions contain the specified query string
 * @apiQuery boolean is_starred? If true, returns only templates with at least one "star".
 * @apiQuery boolean is_creator? If true, returns only templates that the caller created.
 * @apiQuery string(enum: 'private_shared' | 'private' | 'shared' | 'public') visibility? Return only templates with the specified visibility.
 * @apiQuery string(enum: 'created_at' | 'updated_at' | 'name' | 'last_used_at' | 'counter' | 'star_counter') sort_by? Return results sorted by this criteria
 * @apiQuery boolean ascending? Set true/false to override the sort direction. Note that the default depends on `sort_by`. Date-based sorts default to descending, while name defaults to ascending.
 * @apiQuery integer(default: 10) rows? Limit the number of rows returned (max 100)
 * @apiQuery integer(default: 0) page? Specify which page of results to return
 * @apiSuccess integer(format: int32) count The total number of records matching the query, helpful for pagination
 * @apiSuccess integer(format: int32) rows The number of rows returned in this response page
 * @apiSuccess integer(format: int32) page The page number of this response
 * @apiSuccess array(items: ITemplate) templates List of templates found
 *
 * @sdkOperation template.getTemplates
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const getTemplates = (endpoint: VerdocsEndpoint, params?: IGetTemplatesParams) =>
  endpoint.api //
    .get<{count: number; rows: number; page: number; templates: ITemplate[]}>('/v2/templates', {params})
    .then((r) => r.data);

/**
 * Get one template by its ID. Note that the caller must have at least View access to the template.
 *
 * ```typescript
 * import {getTemplate} from '@verdocs/js-sdk/Templates';
 *
 * const template = await getTemplate((VerdocsEndpoint.getDefault(), '83da3d70-7857-4392-b876-c4592a304bc9');
 * ```
 *
 * @group Templates
 * @api GET /v2/templates/:template_id Get a template.
 * @apiSuccess ITemplate . The requested template
 *
 * @sdkOperation template.getTemplate
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const getTemplate = (endpoint: VerdocsEndpoint, templateId: string) => {
  return endpoint.api //
    .get<ITemplate>(`/v2/templates/${templateId}`)
    .then((r) => {
      const template = r.data;

      // Post-process the template to upgrade to new data fields
      if (!template.documents && template.template_documents) {
        template.documents = template.template_documents;
      }

      template.documents?.forEach((document) => {
        if (!document.order) {
          document.order = 0;
        }

        if (document.page_numbers) {
          document.pages = document.page_numbers;
        }
      });

      // Temporary upgrade from legacy app
      template.fields?.forEach((field) => {
        if ((field as any).setting) {
          field.settings = (field as any).setting;
        }
      });

      return template;
    });
};

/**
 * Get the data a template's fields can be filled with: each data key, its type, how many fields use it, whether it's
 * needed, and its options. The JSON Schema describes the prefill_data that createEnvelope accepts for this template,
 * and contract_hash changes only when the contract does, so a CI check can store it and fail when it changes.
 *
 * ```typescript
 * import {getTemplateDataContract} from '@verdocs/js-sdk/Templates';
 *
 * const {keys, contract_hash} = await getTemplateDataContract(VerdocsEndpoint.getDefault(), templateId);
 * ```
 *
 * @group Templates
 * @api GET /v2/templates/:template_id/data-contract Get a template's data contract
 * @apiSuccess IDataContract . The data keys the template reads
 *
 * @sdkOperation template.getTemplateDataContract
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const getTemplateDataContract = (endpoint: VerdocsEndpoint, templateId: string) =>
  endpoint.api //
    .get<IDataContract>(`/v2/templates/${templateId}/data-contract`)
    .then((r) => r.data);

/**
 * Ask a model to suggest cleaner field names, labels, types, and formats, radio groups, conditional rules, and each
 * page's signer. On a template with no fields yet, it suggests fields to place on each page instead. It runs in the
 * background, about a minute for every five pages, and changes nothing on the template; poll getTemplateAnalysis until
 * its status is complete or failed. The organization needs an active envelope plan and its ai_field_suggestions
 * pipeline setting turned on, and only people who can edit the template can ask. While one analysis is running, asking
 * again returns it.
 *
 * ```typescript
 * import {createTemplateAnalysis} from '@verdocs/js-sdk/Templates';
 *
 * const {id} = await createTemplateAnalysis(VerdocsEndpoint.getDefault(), templateId);
 * ```
 *
 * @group Templates
 * @api POST /v2/templates/:template_id/analyses Suggest field cleanup for a template
 * @apiSuccess ITemplateAnalysis . The new analysis, queued
 *
 * @sdkOperation template.createTemplateAnalysis
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const createTemplateAnalysis = (endpoint: VerdocsEndpoint, templateId: string) =>
  endpoint.api //
    .post<ITemplateAnalysis>(`/v2/templates/${templateId}/analyses`)
    .then((r) => r.data);

/**
 * List a template's ten newest analyses, newest first, without their suggestions.
 *
 * ```typescript
 * import {getTemplateAnalyses} from '@verdocs/js-sdk/Templates';
 *
 * const [latest] = await getTemplateAnalyses(VerdocsEndpoint.getDefault(), templateId);
 * ```
 *
 * @group Templates
 * @api GET /v2/templates/:template_id/analyses List a template's analyses
 * @apiSuccess array(items: ITemplateAnalysis) . The newest analyses first
 *
 * @sdkOperation template.getTemplateAnalyses
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const getTemplateAnalyses = (endpoint: VerdocsEndpoint, templateId: string) =>
  endpoint.api //
    .get<ITemplateAnalysis[]>(`/v2/templates/${templateId}/analyses`)
    .then((r) => r.data);

/**
 * Get one analysis, with its suggestions per page once it's complete.
 *
 * ```typescript
 * import {getTemplateAnalysis} from '@verdocs/js-sdk/Templates';
 *
 * const analysis = await getTemplateAnalysis(VerdocsEndpoint.getDefault(), templateId, analysisId);
 * ```
 *
 * @group Templates
 * @api GET /v2/templates/:template_id/analyses/:analysis_id Get a template analysis
 * @apiSuccess ITemplateAnalysis . The analysis and its suggestions
 *
 * @sdkOperation template.getTemplateAnalysis
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const getTemplateAnalysis = (endpoint: VerdocsEndpoint, templateId: string, analysisId: string) =>
  endpoint.api //
    .get<ITemplateAnalysis>(`/v2/templates/${templateId}/analyses/${analysisId}`)
    .then((r) => r.data);

/**
 * Represents a document to be attached to a template via an externally-accessible URI. A copy of the document will be
 * downloaded from the specified URI. Note that the URI will be accessed without headers or other authorization methods
 * set, so the URI itself must encode any security tokens or keys required to access the file.
 */
export interface IDocumentFromUri {
  /** The URI to retrieve the file from. */
  uri: string;
  /** A name for the attachment. */
  name: string;
}

/**
 * Represents a document to be attached to a template via a Base64-encoded string attachment. This is the best option
 * for maximum security but there is a 10MB size limit for the entire creation request. Requests attaching larger files
 * should use `IDocumentFromUri` or add attachments via `createTemplateDocument` after creating the template.
 */
export interface IDocumentFromData {
  /** Base64-encoded file data. */
  data: string;
  /** A name for the attachment. */
  name: string;
}

export interface ITemplateCreateParams {
  /** Name for the template to create. */
  name: string;
  /**
   * If set, the visibility level for the template.
   */
  visibility?: TTemplateVisibility;
  /**
   * Optional (defaults to true). Personal templates are only visible to the owner. Non-personal templates are shared
   * within the user's organization.
   * @deprecated. See visibility.
   */
  is_personal?: boolean;
  /**
   * Optional (defaults to false). Public templates may be found (via search) and viewed by anyone.
   * @deprecated. See visibility.
   */
  is_public?: boolean;
  /** Optional (defaults to EVERYONE_AS_CREATOR). Who may create and send envelopes using this template. */
  sender?: TTemplateSender;
  /** Delay (in seconds) before the first reminder is sent (min: 4hrs). Set to 0 or null to disable. */
  initial_reminder?: number;
  /** Delay (in seconds) before subsequent remidners are sent (min: 12hrs). Set to 0 or null to disable. */
  followup_reminders?: number;
  /** Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14. */
  max_reminder_days?: number;
  /** Optional description for the template to help identify it. */
  description?: string;
  /** The data catalog its fields' data keys come from. Defaults to the organization's current default, which the template keeps if the default changes. */
  data_catalog_id?: string | null;
  /**
   * Optional list of roles to create. Documents are required if roles or fields will also be specified. Files may
   * be attached via a number of methods (browser File object, remote URI reference, or Base64-encoded string) but
   * all entries must of of the same type. If browser File objects are provided, the request will use a FORM POST
   * call, otherwise it will use traditional XHR.
   */
  documents?: File[] | IDocumentFromUri[] | IDocumentFromData[];
  /**
   * Optional list of roles to create. Note that if roles are not included in the request, fields will be ignored.
   */
  roles?: IRole[];
  /**
   * Optional settings for the documents' text tags, matched by alias or by role_name and name. Entries that match no
   * tag are skipped.
   */
  fields?: (ICreateFieldFromTextTag | ITemplateField)[];
}

const ALLOWED_CREATE_FIELDS: (keyof ITemplateCreateParams)[] = [
  'name',
  'is_personal',
  'is_public',
  'sender',
  'description',
  'roles',
  'fields',
  'data_catalog_id',
];

/**
 * Create a template.
 *
 * ```typescript
 * import {createTemplate} from '@verdocs/js-sdk/Templates';
 *
 * const newTemplate = await createTemplate((VerdocsEndpoint.getDefault(), {...});
 * ```
 *
 * @group Templates
 * @api POST /v2/templates Create a template
 * @apiBody string name Template name
 * @apiBody string description? Optional description
 * @apiBody TTemplateVisibility visibility? Visibility setting
 * @apiBody boolean is_personal? Deprecated. If true, the template is personal and can only be seen by the caller. (Use "visibility" for new calls.)
 * @apiBody boolean is_public? Deprecated. If true, the template is public and can be seen by anybody. (Use "visibility" for new calls.)
 * @apiBody TTemplateSender sender? Who may send envelopes using this template
 * @apiBody string data_catalog_id? The data catalog its fields' data keys come from. Defaults to the organization's current default, which the template keeps if the default changes.
 * @apiBody number initial_reminder? Delay (in seconds) before the first reminder is sent (min: 4hrs). Set to 0 or null to disable.
 * @apiBody number followup_reminders? Delay (in seconds) before the subsequent reminders are sent (min: 12hrs). Set to 0 or null to disable.
 * @apiBody number max_reminder_days? Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14.
 * @apiBody array(items:object) documents? Optional list of documents to attach to the template
 * @apiBody array(items:IRole) roles? Optional list of roles to create. Note that if roles are not included in the request, fields will be ignored.
 * @apiBody array(items:ICreateFieldFromTextTag) fields? Optional settings for the documents' text tags, matched by alias or by role_name and name. Entries that match no tag are skipped.
 * @apiSuccess ITemplate . The newly-created template
 *
 * @sdkOperation template.createTemplate
 * @sdkGroup Template
 * @sdkPage Endpoints
 * @sdkGettingStarted
 */
export const createTemplate = (
  endpoint: VerdocsEndpoint,
  params: ITemplateCreateParams,
  onUploadProgress?: (percent: number, loadedBytes: number, totalBytes: number) => void,
) => {
  const options = {
    timeout: 120000,
    onUploadProgress: (event: any) => {
      const total = event.total || 1;
      const loaded = event.loaded || 0;
      onUploadProgress?.(Math.floor((loaded * 100) / (total || 1)), loaded, total || 1);
    },
  };

  if (params.documents && params.documents[0] instanceof File) {
    const formData = new FormData();
    ALLOWED_CREATE_FIELDS.forEach((allowedKey) => {
      if (params[allowedKey as keyof ITemplateCreateParams] !== undefined) {
        formData.append(allowedKey, params[allowedKey] as any);
      }
    });

    params.documents.forEach((file) => {
      formData.append('documents', file as never as File, file.name);
    });

    return endpoint.api.post<ITemplate>('/v2/templates', formData, options).then((r) => r.data);
  } else {
    return endpoint.api.post<ITemplate>('/v2/templates', params, options).then((r) => r.data);
  }
};

/**
 * Duplicate a template. Creates a complete clone, including all settings (e.g. reminders), fields,
 * roles, and documents. The new template will be owned by the caller.
 *
 * ```typescript
 * import {duplicateTemplate} from '@verdocs/js-sdk/Templates';
 *
 * const newTemplate = await duplicateTemplate((VerdocsEndpoint.getDefault(), originalTemplateId, 'My Template Copy');
 * ```
 *
 * @group Templates
 * @api PUT /v2/templates/:template_id Perform an operation on a template
 * @apiBody string(enum:'duplicate') action Action to perform
 * @apiBody string name? If duplicating the template, a name for the new copy
 * @apiSuccess ITemplate . The newly-copied template
 *
 * @sdkOperation template.duplicateTemplate
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const duplicateTemplate = (endpoint: VerdocsEndpoint, templateId: string, name: string) =>
  endpoint.api //
    .put<ITemplate>(`/v2/templates/${templateId}`, {action: 'duplicate', name})
    .then((r) => r.data);

export interface ITemplateCreateFromSharepointParams {
  /** Name for the template to create. */
  name: string;
  /** The site ID the source file is in. */
  siteId: string;
  /** The item ID of the source file. */
  itemId: string;
  /**
   * On-Behalf-Of access token generated for the request. This must have an audience of "https://graph.microsoft.com"
   * with Read access to the source file. This token is used ephemerally and discarded after the request, but it is
   * still recommended that you generate it with the minimal permissions possible.
   */
  oboToken: string;
}

/**
 * Create a template from a Sharepoint asset.
 *
 * ```typescript
 * import {createTemplateFromSharepoint} from '@verdocs/js-sdk/Templates';
 *
 * const newTemplate = await createTemplateFromSharepoint((VerdocsEndpoint.getDefault(), {...});
 * ```
 *
 * @group Templates
 * @api POST /v2/templates/from-sharepoint Create a template from an asset in Sharepoint
 * @apiBody string name Name for the new template
 * @apiBody string siteId Name for the new template
 * @apiBody string itemId Name for the new template
 * @apiBody string oboToken On-Behalf-Of token for calls to Sharepoint. Should be generated as a short-expiration token with at least Read privileges to the siteId/itemId. This token will be discarded after being used.
 * @apiSuccess ITemplate . The newly-created template
 *
 * @sdkOperation template.createTemplateFromSharepoint
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const createTemplateFromSharepoint = (endpoint: VerdocsEndpoint, params: ITemplateCreateFromSharepointParams) => {
  const options = {
    timeout: 120000,
  };

  return endpoint.api.post<ITemplate>('/v2/templates/from-sharepoint', params, options).then((r) => r.data);
};

/**
 * Update a template.
 *
 * ```typescript
 * import {updateTemplate} from '@verdocs/js-sdk/Templates';
 *
 * const updatedTemplate = await updateTemplate((VerdocsEndpoint.getDefault(), '83da3d70-7857-4392-b876-c4592a304bc9', { name: 'New Name' });
 * ```
 *
 * @group Templates
 * @api PATCH /v2/templates/:template_id Update a template
 * @apiBody string name? Template name
 * @apiBody string description? Optional description
 * @apiBody TTemplateVisibility visibility? Visibility setting
 * @apiBody boolean is_personal? Deprecated. If true, the template is personal and can only be seen by the caller. (Use "visibility" for new calls.)
 * @apiBody boolean is_public? Deprecated. If true, the template is public and can be seen by anybody. (Use "visibility" for new calls.)
 * @apiBody TTemplateSender sender? Who may send envelopes using this template
 * @apiBody string data_catalog_id? The data catalog its fields' data keys come from. Null switches it to the organization's current default.
 * @apiBody number initial_reminder? Delay in ms before the first reminder is sent (min: 4hrs). Set to 0 or null to disable.
 * @apiBody number followup_reminders? Delay in ms before the subsequent reminders are sent (min: 12hrs). Set to 0 or null to disable.
 * @apiBody number max_reminder_days? Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14.
 * @apiSuccess ITemplate . The updated template
 *
 * @sdkOperation template.updateTemplate
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const updateTemplate = (endpoint: VerdocsEndpoint, templateId: string, params: Partial<ITemplateCreateParams>) =>
  endpoint.api //
    .patch<ITemplate>(`/v2/templates/${templateId}`, params)
    .then((r) => r.data);

/**
 * Delete a template.
 *
 * ```typescript
 * import {deleteTemplate} from '@verdocs/js-sdk/Templates';
 *
 * await deleteTemplate((VerdocsEndpoint.getDefault(), '83da3d70-7857-4392-b876-c4592a304bc9');
 * ```
 *
 * @group Templates
 * @api DELETE /v2/templates/:template_id Delete a template
 * @apiSuccess string . Success
 *
 * @sdkOperation template.deleteTemplate
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const deleteTemplate = (endpoint: VerdocsEndpoint, templateId: string) =>
  endpoint.api //
    .delete<string>(`/v2/templates/${templateId}`)
    .then((r) => r.data);

/**
 * Star a template for the caller, or remove the caller's star if they already starred it. Anyone in
 * the template's organization who can see it may star it. Starring doesn't count as an "update".
 *
 * ```typescript
 * import {toggleTemplateStar} from '@verdocs/js-sdk/Templates';
 *
 * const {star_counter} = await toggleTemplateStar(VerdocsEndpoint.getDefault(), '83da3d70-7857-4392-b876-c4592a304bc9');
 * ```
 *
 * @group Templates
 * @api POST /v2/templates/:template_id/stars/toggle Toggle template star
 * @apiParam string(format:uuid) template_id The template to star or unstar.
 * @apiSuccess ITemplate . The template with its updated `star_counter`.
 *
 * @sdkOperation template.toggleTemplateStar
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const toggleTemplateStar = (endpoint: VerdocsEndpoint, templateId: string) =>
  endpoint.api //
    .post<ITemplate>(`/v2/templates/${templateId}/stars/toggle`)
    .then((r) => r.data);

/**
 * Send feedback about a template to the Verdocs team, with optional details. This endpoint is intended to be
 * used by template maintainers to report field-auto-detection and formatting issues, not by signers. Verdocs
 * does not provide a formal response SLA or request routing/handling commitment for submissions via this
 * endpoint.
 *
 * ```typescript
 * import {sendTemplateFeedback} from '@verdocs/js-sdk/Templates';
 *
 * await sendTemplateFeedback(VerdocsEndpoint.getDefault(), templateId, {comments: 'The date fields on page 2 were missed.', page: 2});
 * ```
 *
 * @group Templates
 * @api POST /v2/templates/:template_id/feedback Send template feedback
 * @apiParam string(format:uuid) template_id The template ID the feedback refers to.
 * @apiBody string comments Feedback body, max 4000 chars.
 * @apiBody string source? The part of the app the feedback came from, e.g. "field-suggestions". Max 64 characters.
 * @apiBody integer page? The page the sender was viewing (1-based).
 * @apiBody integer page_count? Total pages in the template's documents.
 * @apiBody number scroll_percent? How far down the document the sender had scrolled, from 0 to 100.
 * @apiBody string viewport? Browser viewport size, e.g. "1440x900".
 * @apiBody string screen? Screen size, e.g. "2560x1440".
 * @apiBody number zoom? Zoom level of the document view, e.g. 1.25.
 * @apiBody string language? Browser language, e.g. "en-US".
 * @apiBody string url? URL of the page the feedback came from.
 * @apiSuccess string . Success
 *
 * @sdkOperation template.sendTemplateFeedback
 * @sdkGroup Template
 * @sdkPage Endpoints
 */
export const sendTemplateFeedback = (endpoint: VerdocsEndpoint, templateId: string, params: ITemplateFeedbackRequest) =>
  endpoint.api //
    .post<TBasicResponse>(`/v2/templates/${templateId}/feedback`, params)
    .then((r) => r.data);
