import { IEnvelope, IEnvelopeDocument, IEnvelopeField, IEnvelopeFieldSettings } from '../Models';
import { TEnvelopeUpdateResult } from '../BaseTypes';
import { VerdocsEndpoint } from '../VerdocsEndpoint';
import { retryOnceOnTimeout } from '../Utils/Retry';
import { IEnvelopeDryRun, IPrefillResult, TCreateEnvelopeRequest } from './Types';

// TODO: We need to re-review all of the models and input types/docs to be sure they match the latest
//  API work.
// INIT

/**
 * Create an envelope
 *
 * ```typescript
 * import {Envelopes, ICreateEnvelopeRole, ICreateEnvelopeRequest} from '@verdocs/js-sdk/Envelopes';
 *
 * const role1: ICreateEnvelopeRole = {
 *   type: 'signer',
 *   name: 'Seller',
 *   first_name: 'Paige',
 *   last_name: 'Turner',
 *   email: 'paige.turner@nomail.com',
 *   phone: '',
 *   sequence: 1,
 *   delegator: false,
 *   message: '',
 * };
 *
 * const role2: ICreateEnvelopeRole = {
 *   type: 'signer',
 *   name: 'Buyer',
 *   first_name: 'Power',
 *   last_name: 'Power',
 *   email: 'will.power@nomail.com',
 *   phone: '',
 *   sequence: 2,
 *   delegator: false,
 *   message: '',
 * };
 *
 * const request: ICreateEnvelopeRequest = {template_id: 'd2338742-f3a1-465b-8592-806587413cc1', name: 'Bill of Sale', roles: [role1, role2]};
 * const {id, recipients} = await Envelopes.createEnvelope(VerdocsEndpoint.getDefault(), request);
 * ```
 *
 * @group Envelopes
 * @sdkOperation envelope.createEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 * @sdkGettingStarted
 * @api POST /v2/envelopes Create Envelope
 * @apiBody string(format:uuid) template_id If using a template, the ID of the template to copy
 * @apiBody array(items:ICreateEnvelopeRecipientDirectly) recipients A list of recipients to include in the workflow. Must specify one recipient to match each template Role, except optional roles (required false), which may be left out. An optional role left out is dropped from the envelope along with its fields.
 * @apiBody array(items:IEnvelopeDocument) documents? If not using a template, a list of documents to include in the envelope.
 * @apiBody array(items:IEnvelopeField) fields? If not using a template, a list of fields to include in the envelope, or settings for the documents' text tags (see ICreateFieldFromTextTag).
 * @apiBody string name? Override the name of the envelope (defaults to the template name).
 * @apiBody string description? Override the description of the envelope (defaults to the template description).
 * @apiBody boolean no_contact? If set to true, no email or SMS messages will be sent to any recipients.
 * @apiBody integer(min: 0) initial_reminder? Override the template initial-reminder setting in ms.
 * @apiBody integer(min: 0) followup_reminders? Override the template initial-reminder setting in ms.
 * @apiBody number max_reminder_days? Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14.
 * @apiBody string expires_at? If set, the envelope expires at this date and time and its status becomes 'expired'. Must be at least 1 day in the future.
 * @apiBody string timezone? Define the long-form timezone.
 * @apiBody string locale? Define the locale code.
 * @apiBody object prefill_data? Values for fields that have a data_key, keyed by data_key. Nested objects and dotted keys mean the same key. With a template_id, a fields entry for the same field wins; without one, a field that already has a default keeps it. The response then includes prefill_result, with how many fields were filled and any keys that went unused, were missing, or didn't fit their field or its format.
 * @apiBody object prefill_options? Set "strict" to true to reject the request, creating nothing, when a key goes unused, a value doesn't fit its field or its format, or the key for a read-only field is missing. Add "ignore_unused": true to still list unused keys without rejecting the request for them.
 * @apiBody string(format:uuid) data_catalog_id? The data catalog the field data_keys come from, recorded on the envelope. Defaults to the template's catalog, then the organization default.
 * @apiBody boolean dry_run? Run every check a real send makes and return the value each field would get (and any prefill_result) without creating or sending anything.
 * @apiSuccess IEnvelope . The newly-created envelope.
 */
export const createEnvelope = async (endpoint: VerdocsEndpoint, request: TCreateEnvelopeRequest) =>
  endpoint.api //
    .post<IEnvelope & { prefill_result?: IPrefillResult }>('/v2/envelopes', request)
    .then((r) => r.data);

/**
 * Check a send without making it: runs every check createEnvelope makes (template access or the documents' text
 * tags, recipients, brand, prefill_data, and strict mode) and returns the value each field would get, without creating
 * an envelope or contacting anyone. This is the dry_run option of POST /v2/envelopes.
 *
 * ```typescript
 * import {previewEnvelope} from '@verdocs/js-sdk/Envelopes';
 *
 * const {fields, prefill_result} = await previewEnvelope(VerdocsEndpoint.getDefault(), request);
 * ```
 *
 * @group Envelopes
 * @sdkOperation envelope.previewEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const previewEnvelope = async (endpoint: VerdocsEndpoint, request: TCreateEnvelopeRequest) =>
  endpoint.api //
    .post<IEnvelopeDryRun>('/v2/envelopes', { ...request, dry_run: true })
    .then((r) => r.data);

/**
 * Get all metadata for an envelope. Note that when called by non-creators (e.g. Recipients)
 * this will return only the **metadata** the caller is allowed to view.
 *
 * @group Envelopes
 * @sdkOperation envelope.getEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 * @api GET /v2/envelopes/:id Get envelope details
 * @apiParam string(format: 'uuid') id The ID of the envelope to retrieve.
 * @apiSuccess IEnvelope . The detailed metadata for the envelope requested
 */
export const getEnvelope = async (endpoint: VerdocsEndpoint, envelopeId: string) =>
  endpoint.api //
    .get<IEnvelope>(`/v2/envelopes/${envelopeId}`)
    .then((r) => r.data);

/**
 * Get all metadata for an envelope document. Note that when called by non-creators (e.g. Recipients)
 * this will return only the **metadata** the caller is allowed to view.
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:id Get envelope document
 * @apiParam string(format: 'uuid') id The ID of the document to retrieve.
 * @apiSuccess IEnvelopeDocument . The detailed metadata for the document requested
 * 
 * @sdkOperation envelope.getEnvelopeDocument
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopeDocument = async (endpoint: VerdocsEndpoint, documentId: string) =>
  endpoint.api //
    .get<IEnvelopeDocument>(`/v2/envelope-documents/${documentId}`)
    .then((r) => r.data);

/**
 * Download a document directly.
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:document_id Download envelope document file
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiQuery string(enum:'file') type Return the document binary content.
 * @apiSuccess string(format:binary) . The document file bytes
 *
 * @sdkOperation envelope.downloadEnvelopeDocument
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const downloadEnvelopeDocument = async (endpoint: VerdocsEndpoint, documentId: string) =>
  retryOnceOnTimeout(() =>
    endpoint.api //
      .get(`/v2/envelope-documents/${documentId}?type=file`, { responseType: 'blob' })
      .then((r) => r.data),
  );

/**
 * Get an envelope document's metadata, or the document itself. If no "type" parameter is specified,
 * the document metadata is returned. If "type" is set to "file", the document binary content is
 * returned with Content-Type set to the MIME type of the file. If "type" is set to "download", a
 * string download link will be returned. If "type" is set to "preview" a string preview link will
 * be returned. This link expires quickly, so it should be accessed immediately and never shared.
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:document_id Preview, Download, or Link to a Document
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiQuery string(enum:'file'|'download'|'preview') type? Download the file directly, generate a download link, or generate a preview link.
 * @apiSuccess string . The generated link.
 * 
 * @sdkOperation envelope.getEnvelopeDocumentDownloadLink
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopeDocumentDownloadLink = async (endpoint: VerdocsEndpoint, documentId: string) =>
  retryOnceOnTimeout(() =>
    endpoint.api //
      .get<string>(`/v2/envelope-documents/${documentId}?type=download`)
      .then((r) => r.data),
  );

/**
 * Generates a single, signed PDF that combines all of an envelope's attached documents along with its completion certificate.
 * Pages within the combined PDF are organized in the order of recipients' actions, preserving the signing workflow sequence.
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:document_id Preview, Download, or Link to a Document
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiQuery string(enum:'file'|'download'|'preview') type? Download the file directly, generate a download link, or generate a preview link.
 * @apiQuery boolean(default: false) combined?
 * @apiSuccess string . The generated link.
 * 
 * @sdkOperation envelope.getCombinedEnvelopeDocumentDownloadLink
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getCombinedEnvelopeDocumentDownloadLink = async (endpoint: VerdocsEndpoint, documentId: string) =>
  retryOnceOnTimeout(() =>
    endpoint.api //
      .get<string>(`/v2/envelope-documents/${documentId}?type=download&combined=true`)
      .then((r) => r.data),
  );

/**
 * Get a pre-signed preview link for an Envelope Document. This link expires quickly, so it should
 * be accessed immediately and never shared. Content-Disposition will be set to "inline".
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:document_id Get envelope document preview link
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiQuery string(enum:'preview') type Generate a preview link.
 * @apiSuccess string . The generated preview link
 *
 * @sdkOperation envelope.getEnvelopeDocumentPreviewLink
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopeDocumentPreviewLink = async (endpoint: VerdocsEndpoint, documentId: string) =>
  retryOnceOnTimeout(() =>
    endpoint.api //
      .get<string>(`/v2/envelope-documents/${documentId}?type=preview`)
      .then((r) => r.data),
  );

// NOTE: cancelEnvelope and resetEnvelope both call PUT /v2/envelopes/:id. The OpenAPI generator keeps only the last
// function it sees for a path and method, so both are tagged for the whole operation.

/**
 * Cancel an Envelope.
 *
 * @group Envelopes
 * @api PUT /v2/envelopes/:id Cancel or reset envelope
 * @apiParam string(format: 'uuid') id The ID of the envelope to operate on.
 * @apiBody string(enum: 'cancel'|'reset') action The action to perform. "cancel" ends the envelope permanently. "reset" revives an expired envelope, or one stalled on a recipient who failed authentication.
 * @apiBody string(format: 'date-time') expires_at? Only used with "reset". New expiration date, which must be in the future. If omitted, the envelope's expiration will be extended by its original lifetime.
 * @apiSuccess IEnvelope . The updated envelope.
 *
 * @sdkOperation envelope.cancelEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const cancelEnvelope = async (endpoint: VerdocsEndpoint, envelopeId: string) =>
  endpoint.api //
    .put<TEnvelopeUpdateResult>(`/v2/envelopes/${envelopeId}`, { action: 'cancel' })
    .then((r) => r.data);

/**
 * Reset an Envelope. This does two things:
 * - If an envelope workflow has stopped for a "soft" reason (e.g. expiration) it will be reactivated. The expiration date will be extended by its original duration.
 * - If a recipient within the envelope has a "soft" failure (e.g. too many failed authentication attempts) that condition will be cleared. A new invite will be generated unless no_contact is set on the envelope.
 * 
 * Note that "hard" workflow terminators cannot be reset, and will throw an error instead, such as if the envelope was canceled or completed, or if a
 * recipient declined to sign (to comply with CAN-SPAM and other regulations).
 *
 * @group Envelopes
 * @api PUT /v2/envelopes/:id Cancel or reset envelope
 * @apiParam string(format: 'uuid') id The ID of the envelope to operate on.
 * @apiBody string(enum: 'cancel'|'reset') action The action to perform. "cancel" ends the envelope permanently. "reset" revives an expired envelope, or one stalled on a recipient who failed authentication.
 * @apiBody string(format: 'date-time') expires_at? Only used with "reset". New expiration date, which must be in the future. If omitted, the envelope's expiration will be extended by its original lifetime.
 * @apiSuccess IEnvelope . The updated envelope.
 *
 * @sdkOperation envelope.resetEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const resetEnvelope = async (endpoint: VerdocsEndpoint, envelopeId: string, params: { expires_at?: string } = {}) =>
  endpoint.api //
    .put<IEnvelope>(`/v2/envelopes/${envelopeId}`, { action: 'reset', ...params })
    .then((r) => r.data);

/**
 * Get (binary download) a file attached to an Envelope. It is important to use this method
 * rather than a direct A HREF or similar link to set the authorization headers for the
 * request.
 *
 * @deprecated Use getDocumentPreviewLink/getDocumentDownloadLink/downloadDocument instead.
 *
 * @group Envelope Documents
 * @api GET /v2/envelope-documents/:document_id Download envelope document file
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiQuery string(enum:'file') type Return the document binary content.
 * @apiSuccess string(format:binary) . The document file bytes
 *
 * @sdkOperation envelope.getEnvelopeFile
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopeFile = async (endpoint: VerdocsEndpoint, documentId: string) =>
  endpoint.api //
    .get(`/v2/envelope-documents/${documentId}?type=file`, { responseType: 'blob' })
    .then((r) => r.data);

/**
 * Update an envelope's name, sender details, reminders, expiration, visibility, contact setting, or metadata.
 *
 * @group Envelopes
 * @api PATCH /v2/envelopes/:id Update Envelope
 * @apiParam string(format: 'uuid') id The ID of the envelope to update.
 * @apiBody string name? New name for the envelope
 * @apiBody string sender_name? New Sender Name for the envelope
 * @apiBody string sender_email? New Sender Email for the envelope
 * @apiBody integer(min: 0) initial_reminder? Change the initial-reminder setting (in ms).
 * @apiBody integer(min: 0) followup_reminders? Change the followup-reminder setting (in ms).
 * @apiBody number max_reminder_days? Maximum number of days (after envelope creation) for which reminders will be sent. Defaults to 14.
 * @apiBody string expires_at? When the envelope expires. At that point its status becomes 'expired', and the owner can revive it with resetEnvelope.
 * @apiBody string(enum:'private'|'shared') visibility? Change the envelope's visibility setting
 * @apiBody boolean no_contact? If set to true, no email or SMS messages will be sent to any recipients.
 * @apiBody object data? Update the developer-supplied metadata attached to the envelope.
 * @apiSuccess IEnvelope . A copy of the newly-updated envelope.
 *
 * @sdkOperation envelope.updateEnvelope
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 * @sdkGettingStarted
 */
export const updateEnvelope = async (
  endpoint: VerdocsEndpoint,
  envelopeId: string,
  params: Partial<
    Pick<
      IEnvelope,
      | 'name'
      | 'sender_name'
      | 'sender_email'
      | 'initial_reminder'
      | 'followup_reminders'
      | 'expires_at'
      | 'visibility'
      | 'no_contact'
      | 'data'
    >
  >,
) =>
  endpoint.api //
    .patch<IEnvelope>(`/v2/envelopes/${envelopeId}`, params)
    .then((r) => r.data);

/**
 * Update an Envelope field. Typically called during the signing process as a Recipient fills in fields.
 *
 * @group Envelopes
 * @api PUT /v2/envelopes/:envelope_id/recipients/:role_name/fields/:field_name Update Envelope Field
 * @apiParam string(format: 'uuid') envelope_id The ID of the envelope to retrieve.
 * @apiParam string role_name The recipient role name.
 * @apiParam string field_name The name of the field to update. Be sure to URL-encode the value.
 * @apiBody string value The value to set. For signature/initial fields, the UUID of the signature/initial block. For attachment fields, a file uploaded in a FORM-POST field named "document". For checkbox/radio buttons, a boolean. For all other fields, a string.
 * @apiSuccess IEnvelopeField . A copy of the newly-updated field.
 *
 * @sdkOperation envelope.updateEnvelopeField
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 * @sdkGettingStarted
 */
export const updateEnvelopeField = async (
  endpoint: VerdocsEndpoint,
  envelopeId: string,
  roleName: string,
  fieldName: string,
  value: string,
  prepared: boolean,
) =>
  endpoint.api //
    .put<IEnvelopeField>(`/v2/envelopes/${envelopeId}/recipients/${roleName}/fields/${fieldName}`, {
      value,
      prepared,
    })
    .then((r) => r.data);

/**
 * Upload an attachment to an attachment field.
 *
 * @group Envelopes
 * @api PUT /v2/envelopes/:envelope_id/recipients/:role_name/fields/:field_name Upload envelope field attachment
 * @apiParam string(format: 'uuid') envelope_id The ID of the envelope to update.
 * @apiParam string role_name The recipient role name.
 * @apiParam string field_name The attachment field name to update.
 * @apiBody string(format:binary) document File to upload
 * @apiSuccess IEnvelopeFieldSettings . The updated field settings
 *
 * @sdkOperation envelope.uploadEnvelopeFieldAttachment
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const uploadEnvelopeFieldAttachment = async (
  endpoint: VerdocsEndpoint,
  envelopeId: string,
  roleName: string,
  fieldName: string,
  file: File,
  onUploadProgress?: (percent: number, loadedBytes: number, totalBytes: number) => void,
) => {
  const formData = new FormData();
  formData.append('document', file, file.name);
  formData.append('value', '');

  return endpoint.api //
    .put<IEnvelopeFieldSettings>(`/v2/envelopes/${envelopeId}/recipients/${roleName}/fields/${fieldName}`, formData, {
      timeout: 120000,
      onUploadProgress: (event) => {
        const total = event.total || 1;
        const loaded = event.loaded || 0;
        onUploadProgress?.(Math.floor((loaded * 100) / (total || 1)), loaded, total || 1);
      },
    })
    .then((r) => r.data);
};

/**
 * Delete an attachment. Note that this is not a DELETE endpoint because the field itself is not
 * being deleted. Instead, it is a similar operation to uploading a new attachment, but the
 * omission of the attachment signals the server to delete the current entry.
 *
 * @group Envelopes
 * @api PUT /v2/envelopes/:envelope_id/recipients/:role_name/fields/:field_name Delete envelope field attachment
 * @apiParam string(format: 'uuid') envelope_id The ID of the envelope to update.
 * @apiParam string role_name The recipient role name.
 * @apiParam string field_name The attachment field name to clear.
 * @apiSuccess IEnvelopeFieldSettings . The updated field settings
 *
 * @sdkOperation envelope.deleteEnvelopeFieldAttachment
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const deleteEnvelopeFieldAttachment = async (endpoint: VerdocsEndpoint, envelopeId: string, roleName: string, fieldName: string) => {
  const formData = new FormData();
  // Omitting file is the trigger here

  return endpoint.api //
    .put<IEnvelopeFieldSettings>(`/v2/envelopes/${envelopeId}/recipients/${roleName}/fields/${fieldName}`, formData)
    .then((r) => r.data);
};

/**
 * Get a display URI for a given page in a file attached to an envelope document. These pages are rendered server-side
 * into PNG resources suitable for display in IMG tags although they may be used elsewhere. Note that these are intended
 * for DISPLAY ONLY, are not legally binding documents, and do not contain any encoded metadata from participants.
 *
 * @group Envelopes
 * @api GET /v2/envelope-documents/page-image/:document_id/:variant/:page Get envelope document page display URI
 * @apiParam string(format: 'uuid') document_id The ID of the document to retrieve.
 * @apiParam string(enum: 'original'|'filled') variant The variant of the document to retrieve.
 * @apiParam integer page The page number to retrieve
 * @apiSuccess string . The page display URI. Note that this is a signed URL with a short expiration. It should be used immediately and never databased or cached.
 *
 * @sdkOperation envelope.getEnvelopeDocumentPageDisplayUri
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopeDocumentPageDisplayUri = async (
  endpoint: VerdocsEndpoint,
  documentId: string,
  page: number,
  variant: 'original' | 'filled' | 'certificate' = 'original',
) => endpoint.api.get<string>(`/v2/envelope-documents/page-image/${documentId}/${variant}/${page}`, { timeout: 20000 }).then((r) => r.data);

export interface ITimeRange {
  start: string;
  end: string;
}

export interface IListEnvelopesParams {
  q?: string;
  view?: 'inbox' | 'sent' | 'action' | 'waiting' | 'completed';
  status?: ('complete' | 'pending' | 'in progress' | 'declined' | 'canceled' | 'expired')[];
  include_org?: boolean;
  template_id?: string;
  created_before?: string;
  created_after?: string;
  sort_by?: 'name' | 'created_at' | 'updated_at' | 'canceled_at' | 'status';
  ascending?: boolean;
  rows?: number;
  page?: number;
}

/**
 * Lists all envelopes accessible by the caller, with optional filters.
 *
 * ```typescript
 * import {getEnvelopes} from '@verdocs/js-sdk/Envelopes';
 *
 * const {count, envelopes} = await getEnvelopes((VerdocsEndpoint.getDefault(), { q: 'test' });
 * ```
 *
 * @group Envelopes
 * @api GET /v2/envelopes List envelopes
 * @apiQuery string q? Match envelopes whose name contains this string
 * @apiQuery string(enum: 'inbox' | 'sent' | 'action' | 'waiting' | 'completed') view? Request pre-defined view. `inbox` returns envelopes the caller has been invited to as a recipient, including ones they have since submitted, declined, or failed authentication on. `sent` returns envelopes created by the caller. `action` returns envelopes where action is required by the caller. `waiting` returns envelopes where action is required by anyone. `completed` returns envelopes where all actions are complete.
 * @apiQuery array(items: 'complete' | 'pending' | 'in progress' | 'declined' | 'canceled' | 'expired') status? Match envelopes in one of the specified states.
 * @apiQuery boolean(default: false) include_org? If true, include organizations-shared envelopes
 * @apiQuery string(format: uuid) template_id? Match envelopes created from the specified template ID
 * @apiQuery string(format: date-time) created_before? Match envelopes created before this date
 * @apiQuery string(format: date-time) created_after? Match envelopes created after this date
 * @apiQuery string(enum: 'name' | 'created_at' | 'updated_at' | 'canceled_at' | 'status') sort_by? Return results sorted by this criteria
 * @apiQuery boolean ascending? Set true/false to override the sort direction. Note that the default depends on `sort_by`. Date-based sorts default to descending, while name and status default to ascending.
 * @apiQuery integer(default: 20) rows? Limit the number of rows returned
 * @apiQuery integer(default: 0) page? Specify which page of results to return
 * @apiSuccess integer(format: int32) count The total number of records matching the query, helpful for pagination
 * @apiSuccess integer(format: int32) rows The number of rows returned in this response page
 * @apiSuccess integer(format: int32) page The page number of this response
 * @apiSuccess array(items: IEnvelope) envelopes List of envelopes found
 *
 * @sdkOperation envelope.getEnvelopes
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopes = (endpoint: VerdocsEndpoint, params?: IListEnvelopesParams) =>
  endpoint.api //
    .get<{ count: number; rows: number; page: number; envelopes: IEnvelope[] }>('/v2/envelopes', { params })
    .then((r) => r.data);

/**
 * Generate a ZIP file containing all data for the specified envelopes. The caller must be the
 * owner of each envelope. The returned ZIP file contains a folder for each envelope.
 *
 * @group Envelopes
 * @api GET /v2/envelopes/zip/:envelope_ids Generate envelope ZIP archive
 * @apiParam string envelope_ids Comma-separated envelope IDs to include in the archive
 * @apiSuccess string(format:binary) . ZIP file bytes
 *
 * @sdkOperation envelope.getEnvelopesZip
 * @sdkGroup Envelope
 * @sdkPage Endpoints
 */
export const getEnvelopesZip = (endpoint: VerdocsEndpoint, envelope_ids: string[]) =>
  endpoint.api //
    .get(`/v2/envelopes/zip/${envelope_ids.join(',')}`, { responseType: 'blob', timeout: 120000 });

/**
 * Utility function to sort fields by page, then by Y coordinate, then by X coordinate.
 * NOTE: This function mutates the input array.
 *
 * @sdkOperation envelope.sortFields
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export function sortFields(
  fields: {
    page?: number | null | undefined;
    x?: number | null | undefined;
    y?: number | null | undefined;
    height?: number | null | undefined;
  }[],
) {
  fields.sort((a, b) => {
    const aPage = a.page || 0;
    const bPage = b.page || 0;
    const aX = a.x || 0;
    const aY = (a.y || 0) + (a.height || 0);
    const bX = b.x || 0;
    const bY = (b.y || 0) + (b.height || 0);

    if (aPage !== bPage) {
      return aPage - bPage;
    }

    const divaY = Math.floor(aY / 5);
    const divbY = Math.floor(bY / 5);
    if (divaY !== divbY) {
      // Unlike the other properties, Y coordinates have 0,0 at the BOTTOM LEFT corner, so
      // we need to sort descending (b first) on this one.
      return divbY - divaY;
    }

    return aX - bX;
  });

  return fields;
}

/**
 * Utility function to sort documents by their order, falling back to created_at.
 * NOTE: This function mutates the input array.
 *
 * @sdkOperation envelope.sortDocuments
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export function sortDocuments(documents: { order: number; created_at: Date | string }[]) {
  // The Date conversion is unnecessary 90% of the time but is safer, and this isn't something
  // we do much of so in reality it has almmost no impact.
  return documents.sort((a, b) => a.order - b.order || new Date(a.created_at).getTime() - new Date(b.created_at).getTime());
}

/**
 * Utility function to sort documents by their order, falling back to created_at.
 * NOTE: This function mutates the input array.
 *
 * @sdkOperation envelope.sortRecipients
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export function sortRecipients(recipients?: { sequence: number; order: number }[]) {
  return recipients?.sort((a, b) => a.sequence - b.sequence || a.order - b.order);
}
