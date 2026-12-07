/**
 * Various helpers to identify available operations for an envelope by a user.
 *
 * @module
 */

import {IEnvelope, IProfile, IRecipient} from '../Models';
import {TSession} from '../Sessions';

/**
 * Check to see if the profile ID owns the envelope.
 *
 * @sdkOperation envelope.isEnvelopeOwner
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const isEnvelopeOwner = (profile_id: string | null | undefined, envelope: IEnvelope) => envelope.profile_id === profile_id;

/**
 * Check to see if the profile ID is a recipient within the envelope.
 *
 * @sdkOperation envelope.isEnvelopeRecipient
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const isEnvelopeRecipient = (profile_id: string | null | undefined, envelope: IEnvelope) =>
  (envelope.recipients || []).some((recipient) => recipient.profile_id === profile_id);

/**
 * Check to see if the profile ID is the envelope's sender or one of the recipients.
 *
 * @sdkOperation envelope.canAccessEnvelope
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const canAccessEnvelope = (profile_id: string | null | undefined, envelope: IEnvelope) =>
  isEnvelopeOwner(profile_id, envelope) || isEnvelopeRecipient(profile_id, envelope);

/**
 * Check to see if the user owns the envelope.
 *
 * @sdkOperation envelope.userIsEnvelopeOwner
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userIsEnvelopeOwner = (profile: IProfile | null | undefined, envelope: IEnvelope) => envelope.profile_id === profile?.id;

/**
 * Check to see if the user is a recipient within the envelope.
 *
 * @sdkOperation envelope.userIsEnvelopeRecipient
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userIsEnvelopeRecipient = (profile: IProfile | null | undefined, envelope: IEnvelope) =>
  (envelope.recipients || []).some((recipient) => recipient.profile_id === profile?.id);

/**
 * Check to see if the profile ID is the envelope's sender or one of the recipients.
 *
 * @sdkOperation envelope.useCanAccessEnvelope
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const useCanAccessEnvelope = (profile: IProfile | null | undefined, envelope: IEnvelope) =>
  userIsEnvelopeOwner(profile, envelope) || userIsEnvelopeRecipient(profile, envelope);

/**
 * Check to see if the envelope has pending actions.
 *
 * @sdkOperation envelope.envelopeIsActive
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const envelopeIsActive = (envelope: IEnvelope) =>
  envelope.status !== 'complete' && envelope.status !== 'declined' && envelope.status !== 'canceled' && envelope.status !== 'expired';

/**
 * Check to see if the envelope has been completed.
 *
 * @sdkOperation envelope.envelopeIsComplete
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const envelopeIsComplete = (envelope: IEnvelope) => envelope.status !== 'complete';

/**
 * Check to see if the user owns the envelope.
 *
 * @sdkOperation envelope.userCanCancelEnvelope
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userCanCancelEnvelope = (profile: IProfile | null | undefined, envelope: IEnvelope) =>
  userIsEnvelopeOwner(profile, envelope) &&
  envelope.status !== 'complete' &&
  envelope.status !== 'declined' &&
  envelope.status !== 'canceled';

/**
 * Check to see if the user owns the envelope.
 *
 * @sdkOperation envelope.userCanFinishEnvelope
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userCanFinishEnvelope = (profile: IProfile | null | undefined, envelope: IEnvelope) =>
  userIsEnvelopeOwner(profile, envelope) &&
  envelope.status !== 'complete' &&
  envelope.status !== 'declined' &&
  envelope.status !== 'canceled' &&
  envelope.status !== 'expired';

const recipientHasFailedAuth = (recipient: IRecipient) =>
  recipient.status === 'failed' || Object.values(recipient.auth_method_states || {}).includes('failed');

/**
 * Check to see if the user can reset the envelope: they own it, and it either expired or has a recipient who failed authentication.
 * This may be used to pre-determine if the envelope may be reset before calling `resetEnvelope`, e.g. to disable a "Reset" button.
 *
 * @sdkOperation envelope.userCanResetEnvelope
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userCanResetEnvelope = (profile: IProfile | null | undefined, envelope: IEnvelope) =>
  userIsEnvelopeOwner(profile, envelope) &&
  (envelope.status === 'expired' ||
    ((envelope.status === 'pending' || envelope.status === 'in progress') && (envelope.recipients || []).some(recipientHasFailedAuth)));

/**
 * Returns true if the recipient has a pending action. Note that this does not necessarily mean the recipient can act (yet).
 *
 * @sdkOperation envelope.recipientHasAction
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const recipientHasAction = (recipient: IRecipient) => !['submitted', 'canceled', 'declined'].includes(recipient.status);

/**
 * Check whether a recipient must finish by signing through eID Easy with a QES, once every recipient has submitted.
 *
 * @group Envelopes
 */
export const isQualifiedRecipient = (recipient: IRecipient | null | undefined) => recipient?.signature_level === 'qualified';

/**
 * Check whether a recipient must finish by signing through eID Easy with an AES (or a QES), once every recipient has
 * submitted. Use isCertificateRecipient when either level will do, e.g. to show the certificate step.
 *
 * @group Envelopes
 */
export const isAdvancedRecipient = (recipient: IRecipient | null | undefined) => recipient?.signature_level === 'advanced';

/**
 * Check whether a recipient must finish by signing through eID Easy with an AES or QES, once every recipient has submitted.
 *
 * @group Envelopes
 */
export const isCertificateRecipient = (recipient: IRecipient | null | undefined) => !!recipient?.signature_level && ['advanced', 'qualified'].includes(recipient.signature_level);

/**
 * Returns the recipients who still have a pending action. Note that not all of these recipients may be able to act (yet).
 *
 * @sdkOperation envelope.getRecipientsWithActions
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const getRecipientsWithActions = (envelope: IEnvelope) =>
  ['complete', 'declined', 'canceled', 'expired'].includes(envelope.status) ? [] : (envelope?.recipients || []).filter(recipientHasAction);

/**
 * Returns true if the recipient can act.
 *
 * @sdkOperation envelope.recipientCanAct
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const recipientCanAct = (recipient: IRecipient, recipientsWithActions: IRecipient[]) =>
  recipient.sequence === recipientsWithActions?.[0]?.sequence;

/**
 * Regardless of if the session is `user` or `signer`, returns the envelope's recipient that matches the user's session.
 *
 * @sdkOperation envelope.getMyRecipient
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const getMyRecipient = (session: TSession, envelope: IEnvelope) =>
  (envelope?.recipients || []).find((r) => r.email === session?.email);

/**
 * Returns true if the user can act.
 *
 * @sdkOperation envelope.userCanAct
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userCanAct = (email: string, recipientsWithActions: IRecipient[]) => {
  const recipient = recipientsWithActions.find((r) => r.email?.toLowerCase() === email?.toLowerCase());
  return recipient && recipient.sequence === recipientsWithActions?.[0]?.sequence;
};

/**
 * Get a recipient from an envelope via an email match.
 *
 * @sdkOperation envelope.getRecipient
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const getRecipient = (email: string, envelope: IEnvelope) =>
  (envelope.recipients || []).find((r) => r.email?.toLowerCase() === email?.toLowerCase());

/**
 * Get a recipient that can act from an envelope via an email match.
 *
 * @sdkOperation envelope.getRecipientWithActions
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const getRecipientWithActions = (email: string, envelope: IEnvelope) => {
  const recipientsWithActions = getRecipientsWithActions(envelope);
  const recipient = recipientsWithActions.find((r) => r.email?.toLowerCase() === email?.toLowerCase());
  return recipient && recipient.sequence === recipientsWithActions?.[0]?.sequence;
};

/**
 * Returns true if the user can act.
 *
 * @sdkOperation envelope.userCanSignNow
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const userCanSignNow = (profile: IProfile | null | undefined, envelope: IEnvelope) => {
  if (!profile) {
    return false;
  }

  const recipientsWithActions = getRecipientsWithActions(envelope);
  const myRecipient = recipientsWithActions.find(
    (r) => r.profile_id === profile?.id || r.email?.toLowerCase() === profile?.email?.toLowerCase(),
  );
  return (
    myRecipient &&
    envelopeIsActive(envelope) &&
    userIsEnvelopeRecipient(profile, envelope) &&
    recipientCanAct(myRecipient, recipientsWithActions)
  );
};

/**
 * @sdkOperation envelope.getNextRecipient
 * @sdkGroup Envelope
 * @sdkPage Helpers
 */
export const getNextRecipient = (envelope: IEnvelope) => {
  const recipientsWithActions = getRecipientsWithActions(envelope);
  return recipientsWithActions?.[0];
};
