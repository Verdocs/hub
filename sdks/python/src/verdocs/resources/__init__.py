"""Resource namespaces that hang off the endpoint classes."""

from .api_keys import ApiKeys, AsyncApiKeys
from .auth import AsyncAuth, Auth
from .brands import AsyncBrands, Brands
from .clickwrap import AsyncClickwrap, Clickwrap
from .contacts import AsyncContacts, Contacts
from .data_catalogs import AsyncDataCatalogs, DataCatalogResolution, DataCatalogs
from .envelopes import AsyncEnvelopes, Envelopes, sort_documents, sort_fields, sort_recipients
from .groups import AsyncGroups, Groups
from .initials import AsyncInitials, Initials
from .invitations import AsyncInvitations, Invitations
from .kba import KBA, AsyncKBA
from .members import AsyncMembers, Members
from .mfa import MFA, AsyncMFA
from .notification_templates import AsyncNotificationTemplates, NotificationTemplates
from .organizations import AsyncOrganizations, Organizations
from .profiles import AsyncProfiles, Profiles
from .recipients import (
    AsyncRecipients,
    Recipients,
    consume_qes_result,
    get_qes_return_url,
    is_id_retake_required,
)
from .sessions import AsyncSessions, Sessions
from .signatures import AsyncSignatures, Signatures
from .template_documents import AsyncTemplateDocuments, TemplateDocuments
from .template_fields import AsyncTemplateFields, TemplateFields
from .template_roles import AsyncTemplateRoles, TemplateRoles, renumber_roles
from .templates import AsyncTemplates, Templates
from .users import AsyncUsers, Users
from .webhooks import AsyncWebhooks, Webhooks

__all__ = [
    "KBA",
    "MFA",
    "ApiKeys",
    "AsyncApiKeys",
    "AsyncAuth",
    "AsyncBrands",
    "AsyncClickwrap",
    "AsyncContacts",
    "AsyncDataCatalogs",
    "AsyncEnvelopes",
    "AsyncGroups",
    "AsyncInitials",
    "AsyncInvitations",
    "AsyncKBA",
    "AsyncMFA",
    "AsyncMembers",
    "AsyncNotificationTemplates",
    "AsyncOrganizations",
    "AsyncProfiles",
    "AsyncRecipients",
    "AsyncSessions",
    "AsyncSignatures",
    "AsyncTemplateDocuments",
    "AsyncTemplateFields",
    "AsyncTemplateRoles",
    "AsyncTemplates",
    "AsyncUsers",
    "AsyncWebhooks",
    "Auth",
    "Brands",
    "Clickwrap",
    "Contacts",
    "DataCatalogResolution",
    "DataCatalogs",
    "Envelopes",
    "Groups",
    "Initials",
    "Invitations",
    "Members",
    "NotificationTemplates",
    "Organizations",
    "Profiles",
    "Recipients",
    "Sessions",
    "Signatures",
    "TemplateDocuments",
    "TemplateFields",
    "TemplateRoles",
    "Templates",
    "Users",
    "Webhooks",
    "consume_qes_result",
    "get_qes_return_url",
    "is_id_retake_required",
    "renumber_roles",
    "sort_documents",
    "sort_fields",
    "sort_recipients",
]
