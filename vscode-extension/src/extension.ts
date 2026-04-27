import * as vscode from 'vscode';
import { exec } from 'child_process';
import * as path from 'path';
import * as fs from 'fs';

const diagnosticCollection = vscode.languages.createDiagnosticCollection('secretScanner');

export function activate(context: vscode.ExtensionContext) {
    // Scan on every file save
    context.subscriptions.push(
        vscode.workspace.onDidSaveTextDocument(doc => scanDocument(doc))
    );

    // Scan the active file on startup
    if (vscode.window.activeTextEditor) {
        scanDocument(vscode.window.activeTextEditor.document);
    }

    // Manual scan command: Ctrl+Shift+P → "Scan Repo for Secrets"
    context.subscriptions.push(
        vscode.commands.registerCommand('secretScanner.scanRepo', () => {
            const repoRoot = vscode.workspace.workspaceFolders?.[0]?.uri.fsPath;
            if (!repoRoot) { vscode.window.showErrorMessage('No workspace open.'); return; }
            runCli(['--path', repoRoot], repoRoot, undefined);
        })
    );

    context.subscriptions.push(diagnosticCollection);
}

function scanDocument(doc: vscode.TextDocument) {
    // Skip non-file documents (output panels, etc.)
    if (doc.uri.scheme !== 'file') { return; }

    const repoRoot = vscode.workspace.workspaceFolders?.[0]?.uri.fsPath;
    if (!repoRoot) { return; }

    runCli(['--path', repoRoot], repoRoot, doc.uri);
}

function runCli(cliArgs: string[], repoRoot: string, targetFile: vscode.Uri | undefined) {
    const cliPath = path.join(repoRoot, 'publish', 'SecretScanner.CLI.exe');

    if (!fs.existsSync(cliPath)) {
        console.warn(`[SecretScanner] CLI not found at ${cliPath}`);
        return;
    }

    const cmd = `"${cliPath}" ${cliArgs.map(a => `"${a}"`).join(' ')}`;

    exec(cmd, { cwd: repoRoot }, (_err, stdout) => {
        const allDiagnostics = new Map<string, vscode.Diagnostic[]>();

        for (const line of stdout.split('\n')) {
            // Parse: "  [SecretType]  C:\path\to\file  line 5"
            const match = line.match(/^\s*\[(.+?)\]\s+(.+?)\s+line (\d+)/);
            if (!match) { continue; }

            const [, secretType, filePath, lineStr] = match;
            const lineNum = Math.max(0, parseInt(lineStr) - 1);
            const range = new vscode.Range(lineNum, 0, lineNum, Number.MAX_SAFE_INTEGER);

            const diag = new vscode.Diagnostic(
                range,
                `Secret detected: ${secretType} — remove this value and use an environment variable or secrets manager.`,
                vscode.DiagnosticSeverity.Error
            );
            diag.source = 'SecretScanner';

            const key = filePath.trim();
            if (!allDiagnostics.has(key)) { allDiagnostics.set(key, []); }
            allDiagnostics.get(key)!.push(diag);
        }

        // If scanning a specific file, only update that file's diagnostics
        if (targetFile) {
            const key = targetFile.fsPath;
            diagnosticCollection.set(targetFile, allDiagnostics.get(key) ?? []);
        } else {
            diagnosticCollection.clear();
            for (const [filePath, diags] of allDiagnostics) {
                diagnosticCollection.set(vscode.Uri.file(filePath), diags);
            }
        }
    });
}

export function deactivate() {
    diagnosticCollection.clear();
}
