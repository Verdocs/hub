"""Smoke-check that the griffe extractor emits the Auth @sdkOperation set."""

from __future__ import annotations

import json
import subprocess
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
GENERATOR = ROOT / "docs" / "generate_sdk_docs.py"
OUTPUT = ROOT / "sdk-docs.json"

EXPECTED_AUTH_OPERATIONS = {
    "auth.authenticate",
    "auth.changePassword",
    "auth.createCodeChallenge",
    "auth.createCodeVerifier",
    "auth.getMFAChallenge",
    "auth.getMyUser",
    "auth.getOAuth2AuthorizeUrl",
    "auth.getSocialLoginUrl",
    "auth.getSocialProviders",
    "auth.isMFARequired",
    "auth.refreshToken",
    "auth.resendVerification",
    "auth.resetPassword",
    "auth.updateMyPreferences",
    "auth.verifyEmail",
}

EXPECTED_MFA_OPERATIONS = {
    "mfa.disableMFA",
    "mfa.enrollMFA",
    "mfa.getMFAStatus",
    "mfa.regenerateBackupCodes",
    "mfa.verifyMFAEnrollment",
}

EXPECTED_SESSION_OPERATIONS = {
    "session.endCurrentSession",
    "session.getSessions",
    "session.revokeOtherSessions",
    "session.revokeSession",
}

EXPECTED_TEMPLATE_OPERATIONS = {
    "template.canPerformTemplateAction",
    "template.createTemplate",
    "template.createTemplateAnalysis",
    "template.createTemplateFromSharepoint",
    "template.deleteTemplate",
    "template.duplicateTemplate",
    "template.getFieldsForRole",
    "template.getTemplate",
    "template.getTemplateAnalyses",
    "template.getTemplateAnalysis",
    "template.getTemplateDataContract",
    "template.getTemplates",
    "template.hasRequiredPermissions",
    "template.sendTemplateFeedback",
    "template.toggleTemplateStar",
    "template.updateTemplate",
    "template.userCanBuildTemplate",
    "template.userCanChangeOrgVisibility",
    "template.userCanCreateOrgTemplate",
    "template.userCanCreatePersonalTemplate",
    "template.userCanCreatePublicTemplate",
    "template.userCanCreateTemplate",
    "template.userCanDeleteTemplate",
    "template.userCanMakeTemplatePrivate",
    "template.userCanMakeTemplatePublic",
    "template.userCanMakeTemplateShared",
    "template.userCanPreviewTemplate",
    "template.userCanReadTemplate",
    "template.userCanSendTemplate",
    "template.userCanUpdateTemplate",
    "template.userHasSharedTemplate",
    "template.userIsTemplateCreator",
}


def test_generate_sdk_docs_emits_auth_operations():
    result = subprocess.run([sys.executable, str(GENERATOR)], cwd=ROOT, check=True, capture_output=True, text=True)
    assert "Wrote sdk-docs.json" in result.stdout

    model = json.loads(OUTPUT.read_text(encoding="utf-8"))
    expected_language = "python"
    assert model["language"] == expected_language
    assert model["package"] == "verdocs"
    assert "auth" in model["groups"]

    auth_symbols = model["groups"]["auth"]["symbols"]
    assert set(auth_symbols) == EXPECTED_AUTH_OPERATIONS

    authenticate = auth_symbols["auth.authenticate"]
    expected_getting_started = True
    assert authenticate["gettingStarted"] is expected_getting_started
    assert authenticate["kind"] == "function"
    assert authenticate["page"] == "Endpoints"
    assert authenticate["resource"] == "function"
    assert authenticate["examples"][0]["language"] == "python"
    assert "PasswordGrantRequest" in authenticate["examples"][0]["code"]

    # The PKCE and MFA challenge helpers are module functions on the Helpers page.
    assert auth_symbols["auth.createCodeChallenge"]["page"] == "Helpers"
    assert auth_symbols["auth.getSocialProviders"]["page"] == "Endpoints"

    assert set(model["groups"]["mfa"]["symbols"]) == EXPECTED_MFA_OPERATIONS
    assert set(model["groups"]["session"]["symbols"]) == EXPECTED_SESSION_OPERATIONS

    template_symbols = model["groups"]["template"]["symbols"]
    assert set(template_symbols) == EXPECTED_TEMPLATE_OPERATIONS

    create_template = template_symbols["template.createTemplate"]
    expected_getting_started = True
    assert create_template["gettingStarted"] is expected_getting_started
    assert create_template["page"] == "Endpoints"
    assert create_template["examples"][0]["language"] == "python"
    assert "TemplateCreateParams" in create_template["examples"][0]["code"]


def test_generate_sdk_docs_emits_module_helpers():
    # Helpers in modules beyond permissions and validators (colors, locales,
    # field math, the sort and renumber helpers) belong on the Helpers page too.
    subprocess.run([sys.executable, str(GENERATOR)], cwd=ROOT, check=True, capture_output=True, text=True)
    model = json.loads(OUTPUT.read_text(encoding="utf-8"))
    groups = model["groups"]

    assert set(groups["color"]["symbols"]) == {
        "color.getRGB",
        "color.getRGBA",
        "color.getRoleColor",
        "color.nameToRGBA",
    }
    # The field group also holds the template field endpoints.
    assert {
        "field.blobToBase64",
        "field.getRLeft",
        "field.getRTop",
        "field.getRValue",
        "field.rescale",
    } <= set(groups["field"]["symbols"])
    assert "locale.getMatchingCountry" in groups["locale"]["symbols"]

    envelope_symbols = groups["envelope"]["symbols"]
    for operation in (
        "envelope.sortFields",
        "envelope.formatFieldNumber",
        "envelope.getFieldFormatProblem",
        "envelope.isFieldValid",
        "envelope.userCanResetEnvelope",
        "envelope.envelopeIsActive",
    ):
        assert envelope_symbols[operation]["page"] == "Helpers"

    assert groups["role"]["symbols"]["role.renumberRoles"]["page"] == "Helpers"
    assert groups["role"]["symbols"]["role.arrangeTemplateRoles"]["page"] == "Endpoints"
    assert "dataCatalog.getDataCatalogs" in groups["datacatalog"]["symbols"]
