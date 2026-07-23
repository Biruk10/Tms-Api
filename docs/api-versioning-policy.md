# TMS API Versioning Policy

This document defines the contract freeze and migration rules for the Training Management System (TMS) API.

## 1. What Counts as a Breaking Change (Requires Major Version Bump)
* Removing or renaming JSON fields in responses.
* Changing HTTP status codes for existing behaviors.
* Adding new required properties to request payloads.
* Tightening validation rules.

## 2. What Counts as Non-Breaking (Additive Changes)
* Adding new optional fields to responses or requests.
* Introducing entirely new endpoints.
* Adding optional query parameters.

## 3. Sunset Policy
Deprecated major versions (like V1) are guaranteed to run for a **minimum of 6 months** after a successor version is released. 
During this period, HTTP responses will contain `Deprecation`, `Sunset`, and `Link` headers pointing to the successor version.