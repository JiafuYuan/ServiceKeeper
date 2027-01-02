var __defProp = Object.defineProperty;
var __defProps = Object.defineProperties;
var __getOwnPropDescs = Object.getOwnPropertyDescriptors;
var __getOwnPropSymbols = Object.getOwnPropertySymbols;
var __hasOwnProp = Object.prototype.hasOwnProperty;
var __propIsEnum = Object.prototype.propertyIsEnumerable;
var __defNormalProp = (obj, key, value) => key in obj ? __defProp(obj, key, { enumerable: true, configurable: true, writable: true, value }) : obj[key] = value;
var __spreadValues = (a2, b) => {
  for (var prop in b || (b = {}))
    if (__hasOwnProp.call(b, prop))
      __defNormalProp(a2, prop, b[prop]);
  if (__getOwnPropSymbols)
    for (var prop of __getOwnPropSymbols(b)) {
      if (__propIsEnum.call(b, prop))
        __defNormalProp(a2, prop, b[prop]);
    }
  return a2;
};
var __spreadProps = (a2, b) => __defProps(a2, __getOwnPropDescs(b));
var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e) {
        reject(e);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e) {
        reject(e);
      }
    };
    var step = (x2) => x2.done ? resolve(x2.value) : Promise.resolve(x2.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as ge, v as M, q as x, y as ye, J as te, r as m, o as p, h as y, i as o, f as s, b as a, V as f, c as h, U as _, g as c, Q as W, R as F, S as xe, aQ as he, T as ke, aA as O, __tla as __tla_0 } from "./index-ppRIOr_2.js";
import { _ as Ve, __tla as __tla_1 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-BWBO3Zkf.js";
import { D as H, h as we, j as Pe, __tla as __tla_2 } from "./service-DkHYFQrE.js";
let dt;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_2;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Ee, Ne, Se, De, Te, Ce, Le, ze, Ae, Re, We, Ue, $e, Be, Me, Fe, Oe, He, Ke, qe, je, Xe, Ze, Ie, Ge, Qe, Je, Ye, et, tt, lt, at;
  Ee = {
    class: "flex flex-col gap-4"
  };
  Ne = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  Se = s("div", {
    class: "text-sm font-medium"
  }, "1. \u4E0A\u4F20\u7A0B\u5E8F\u538B\u7F29\u5305 (.zip)", -1);
  De = s("div", {
    class: "py-2"
  }, [
    s("div", {
      class: "text-sm text-gray-600 dark:text-gray-300"
    }, [
      c(" \u5C06\u7A0B\u5E8F "),
      s("strong", null, ".zip"),
      c(" \u538B\u7F29\u5305\u62D6\u62FD\u5230\u6B64\u5904\uFF0C\u6216 "),
      s("span", {
        class: "text-blue-500"
      }, "\u70B9\u51FB\u9009\u62E9\u6587\u4EF6")
    ]),
    s("div", {
      class: "text-xs text-gray-400 mt-1"
    }, " \u670D\u52A1\u7AEF\u81EA\u52A8\u6267\u884C\u5B89\u5168\u9884\u68C0\u5E76\u5206\u6790 .NET AppHost / .NET DLL / EXE \u542F\u52A8\u5019\u9009\uFF08\u4EC5\u89E3\u538B\u4E0E\u5EFA\u6863\uFF0C\u4E0D\u4F1A\u81EA\u52A8\u5B89\u88C5 Windows \u670D\u52A1\uFF09 ")
  ], -1);
  Te = {
    key: 2,
    class: "bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 rounded p-3 text-xs flex flex-col gap-1.5"
  };
  Ce = {
    class: "flex items-center justify-between gap-2"
  };
  Le = {
    class: "font-medium text-green-700 dark:text-green-300"
  };
  ze = {
    class: "text-gray-600 dark:text-gray-300 break-all"
  };
  Ae = {
    class: "font-mono"
  };
  Re = {
    class: "flex flex-wrap items-center gap-1"
  };
  We = s("span", {
    class: "text-gray-500"
  }, "\u9876\u5C42\u6761\u76EE\uFF1A", -1);
  Ue = {
    key: 0,
    class: "text-gray-400"
  };
  $e = {
    class: "flex items-center justify-between pt-1 border-t border-green-200/60 dark:border-green-800/60"
  };
  Be = {
    class: "flex items-center gap-2"
  };
  Me = s("span", {
    class: "text-gray-600 dark:text-gray-300"
  }, "\u5265\u79BB\u5355\u4E00\u9876\u5C42\u76EE\u5F55\uFF1A", -1);
  Fe = {
    class: "text-[11px] text-gray-500"
  };
  Oe = {
    class: "border border-gray-200 dark:border-gray-700 rounded p-3 flex flex-col gap-3"
  };
  He = s("div", {
    class: "text-sm font-medium"
  }, "2. \u914D\u7F6E\u670D\u52A1\u4FE1\u606F\u4E0E\u542F\u52A8\u7A0B\u5E8F", -1);
  Ke = {
    class: "w-full flex flex-col gap-1.5"
  };
  qe = {
    key: 0,
    class: "text-xs text-amber-600 dark:text-amber-400"
  };
  je = [
    "onClick"
  ];
  Xe = {
    class: "min-w-0 flex-1"
  };
  Ze = {
    class: "flex flex-wrap items-center gap-1.5"
  };
  Ie = {
    class: "font-mono font-medium"
  };
  Ge = {
    key: 1,
    class: "font-mono text-blue-600 dark:text-blue-400"
  };
  Qe = {
    class: "text-[11px] text-gray-400 mt-0.5 truncate"
  };
  Je = s("div", {
    class: "text-[11px] text-gray-400 mt-0.5"
  }, " \u5B89\u5168\u9650\u5236\uFF1A\u82E5\u76EE\u5F55\u5DF2\u5B58\u5728\u5219\u5FC5\u987B\u4E3A\u7A7A\u76EE\u5F55\uFF0C\u9632\u6B62\u8BEF\u8986\u76D6\u5BBF\u4E3B\u673A\u5DF2\u6709\u7A0B\u5E8F\u3002 ", -1);
  Ye = {
    class: "w-full flex flex-col gap-1.5"
  };
  et = {
    class: "flex flex-wrap gap-1.5 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 min-h-[34px] items-center"
  };
  tt = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  lt = {
    class: "flex gap-2"
  };
  at = {
    class: "flex justify-end gap-2 pt-2 border-t border-gray-200 dark:border-gray-700"
  };
  dt = ge({
    __name: "BootstrapServiceDrawer",
    props: {
      visible: {
        type: Boolean
      }
    },
    emits: [
      "update:visible",
      "created"
    ],
    setup(le, { emit: ae }) {
      const K = le, q = ae, z = M({
        get: () => K.visible,
        set: (r) => q("update:visible", r)
      }), D = x(), S = x(false), P = x(0), E = x(""), u = x(null), n = x(false), N = x(""), T = x(""), U = x(false), C = x(""), e = ye({
        packageToken: "",
        stripTopLevelDirectory: false,
        serviceName: "",
        deployMode: "WindowsService",
        displayName: "",
        description: "",
        workDirectory: "",
        executablePath: "",
        arguments: "",
        stdoutLogPath: "",
        stderrLogPath: "",
        preservePatterns: [
          ...H
        ],
        stopTimeoutSeconds: 30,
        healthCheckSeconds: 15,
        autoRollbackOnFail: true,
        monitorEnabled: true,
        currentVersion: ""
      }), g = M(() => e.deployMode === "WebDirectory"), $ = M(() => u.value ? e.stripTopLevelDirectory ? u.value.candidatesWhenStripped || [] : u.value.candidates || [] : []), j = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/, re = /^[A-Za-z]:[\\/]/, oe = /^\\\\[^\\]+\\[^\\]+/;
      function X(r) {
        for (let t = 0; t < r.length; t++) {
          const d = r.charCodeAt(t);
          if (d <= 31 || d === 127) return true;
        }
        return false;
      }
      const se = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            validator: (r, t, d) => {
              const i = (t != null ? t : "").trim();
              if (!i) {
                d();
                return;
              }
              if (!j.test(i) || i.includes("..")) {
                d(new Error("\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u957F\u5EA6 2~64 \u4F4D\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)"));
                return;
              }
              d();
            },
            trigger: "blur"
          }
        ],
        displayName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u670D\u52A1\u5C55\u793A\u540D\u79F0",
            trigger: "blur"
          }
        ],
        workDirectory: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u76EE\u6807\u5DE5\u4F5C\u76EE\u5F55",
            trigger: "blur"
          },
          {
            validator: (r, t, d) => {
              const i = t != null ? t : "";
              if (!i.trim()) {
                d(new Error("\u8BF7\u8F93\u5165\u76EE\u6807\u5DE5\u4F5C\u76EE\u5F55"));
                return;
              }
              if (X(i)) {
                d(new Error("\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const k = i.trim();
              if (k.includes('"')) {
                d(new Error('\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              if (!re.test(k) && !oe.test(k)) {
                d(new Error("\u5DE5\u4F5C\u76EE\u5F55\u5FC5\u987B\u4E3A Windows \u7EDD\u5BF9\u8DEF\u5F84\uFF08\u4F8B\u5982 D:\\Services\\MyApp\uFF09"));
                return;
              }
              d();
            },
            trigger: "blur"
          }
        ],
        executablePath: [
          {
            validator: (r, t, d) => {
              if (g.value) {
                d();
                return;
              }
              const i = t != null ? t : "";
              if (!i.trim()) {
                d(new Error("\u8BF7\u9009\u62E9\u5019\u9009\u542F\u52A8\u7A0B\u5E8F\u6216\u624B\u52A8\u8F93\u5165\u4E3B\u7A0B\u5E8F\u8DEF\u5F84"));
                return;
              }
              if (X(i)) {
                d(new Error("\u4E3B\u7A0B\u5E8F\u8DEF\u5F84\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              if (i.includes('"')) {
                d(new Error('\u4E3B\u7A0B\u5E8F\u8DEF\u5F84\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              d();
            },
            trigger: "blur"
          }
        ]
      };
      function de(r) {
        return !r || r <= 0 ? "0 B" : r < 1024 ? `${r} B` : r < 1024 * 1024 ? `${(r / 1024).toFixed(1)} KB` : `${(r / (1024 * 1024)).toFixed(2)} MB`;
      }
      function Z(r, t) {
        var _a, _b, _c, _d, _e;
        return ((_c = (_b = (_a = r == null ? void 0 : r.response) == null ? void 0 : _a.data) == null ? void 0 : _b.error) == null ? void 0 : _c.message) || ((_e = (_d = r == null ? void 0 : r.response) == null ? void 0 : _d.data) == null ? void 0 : _e.message) || (r == null ? void 0 : r.message) || t;
      }
      function I(r) {
        return r === "DotNetAppHost" ? {
          label: ".NET AppHost",
          type: "success"
        } : r === "DotNetDll" ? {
          label: ".NET DLL",
          type: "primary"
        } : {
          label: "Native EXE",
          type: "info"
        };
      }
      function A(r) {
        return `${r.kind}:${r.relativePath}`;
      }
      function G(r) {
        var _a;
        C.value = A(r), e.executablePath = r.executablePath, e.arguments = r.arguments || "", (_a = D.value) == null ? void 0 : _a.clearValidate("executablePath");
      }
      function Q(r) {
        if (!r.length) {
          C.value = "";
          return;
        }
        const t = r.find((d) => d.isRecommended) || r[0];
        G(t);
      }
      function ne() {
        var _a;
        S.value = false, P.value = 0, E.value = "", u.value = null, n.value = false, N.value = "", T.value = "", C.value = "", e.packageToken = "", e.stripTopLevelDirectory = false, e.serviceName = "", e.deployMode = "WindowsService", e.displayName = "", e.description = "", e.workDirectory = "", e.executablePath = "", e.arguments = "", e.stdoutLogPath = "", e.stderrLogPath = "", e.preservePatterns = [
          ...H
        ], e.stopTimeoutSeconds = 30, e.healthCheckSeconds = 15, e.autoRollbackOnFail = true, e.monitorEnabled = true, e.currentVersion = "", (_a = D.value) == null ? void 0 : _a.clearValidate();
      }
      function ie(r) {
        return __async(this, null, function* () {
          const t = r.file;
          if (!t.name.toLowerCase().endsWith(".zip")) {
            E.value = "\u4EC5\u652F\u6301\u4E0A\u4F20 .zip \u683C\u5F0F\u7684\u538B\u7F29\u5305\u6587\u4EF6\u3002";
            return;
          }
          S.value = true, P.value = 0, E.value = "", N.value = "", u.value = null;
          try {
            const i = (yield we(t, (b) => {
              P.value = b;
            })).data;
            u.value = i, P.value = 100, e.packageToken = i.packageToken, e.stripTopLevelDirectory = i.suggestedStripTopLevel;
            const k = i.suggestedStripTopLevel ? i.candidatesWhenStripped : i.candidates;
            if (g.value || Q(k || []), !e.serviceName.trim()) {
              const b = i.fileName.replace(/\.zip$/i, "").replace(/[^A-Za-z0-9_.-]+/g, "-").replace(/^[^A-Za-z0-9]+/, "").replace(/\.{2,}/g, ".").slice(0, 48);
              b.length >= 2 && j.test(b) && (e.serviceName = b, e.displayName.trim() || (e.displayName = b));
            }
            O("\u538B\u7F29\u5305\u4E0A\u4F20\u4E0E\u5B89\u5168\u9884\u68C0\u901A\u8FC7", {
              type: "success"
            });
          } catch (d) {
            E.value = Z(d, "\u538B\u7F29\u5305\u4E0A\u4F20\u6216\u5B89\u5168\u9884\u68C0\u5931\u8D25"), u.value = null, e.packageToken = "";
          } finally {
            S.value = false;
          }
        });
      }
      te(() => e.stripTopLevelDirectory, () => {
        !u.value || g.value || Q($.value);
      });
      function ue(r) {
        var _a;
        e.workDirectory = r, (_a = D.value) == null ? void 0 : _a.clearValidate("workDirectory");
      }
      function J() {
        const r = T.value.trim();
        r && (e.preservePatterns.includes(r) || e.preservePatterns.push(r), T.value = "");
      }
      function pe(r) {
        e.preservePatterns = e.preservePatterns.filter((t) => t !== r);
      }
      function ce() {
        e.preservePatterns = [
          ...H
        ];
      }
      function me() {
        return __async(this, null, function* () {
          var _a;
          if (!u.value || !e.packageToken) {
            O("\u8BF7\u5148\u4E0A\u4F20 .zip \u7A0B\u5E8F\u538B\u7F29\u5305\u5E76\u5B8C\u6210\u9884\u68C0", {
              type: "warning"
            });
            return;
          }
          if (yield (_a = D.value) == null ? void 0 : _a.validate().then(() => true).catch(() => false)) {
            n.value = true, N.value = "";
            try {
              const t = __spreadProps(__spreadValues({}, e), {
                serviceName: e.serviceName.trim(),
                displayName: e.displayName.trim(),
                workDirectory: e.workDirectory.trim(),
                executablePath: g.value ? "" : e.executablePath.trim(),
                arguments: g.value ? "" : (e.arguments || "").trim(),
                description: (e.description || "").trim() || void 0,
                currentVersion: (e.currentVersion || "").trim() || void 0,
                stdoutLogPath: (e.stdoutLogPath || "").trim() || void 0,
                stderrLogPath: (e.stderrLogPath || "").trim() || void 0,
                preservePatterns: [
                  ...e.preservePatterns
                ]
              }), d = yield Pe(t), i = g.value ? `\u5DF2\u89E3\u538B\u90E8\u7F72 Web \u7AD9\u70B9\u76EE\u5F55\u5E76\u5B8C\u6210\u5EFA\u6863\u300C${d.data.displayName}\u300D\uFF08Web / \u76EE\u5F55\u53D1\u5E03\u6A21\u5F0F\uFF0C\u65E0\u9700\u5B89\u88C5 Windows \u670D\u52A1\uFF09` : `\u5DF2\u89E3\u538B\u90E8\u7F72\u5E76\u521B\u5EFA\u6258\u7BA1\u670D\u52A1\u300C${d.data.displayName}\u300D\uFF08\u5C1A\u672A\u6CE8\u518C Windows \u670D\u52A1\uFF0C\u53EF\u5728\u5217\u8868\u70B9\u51FB\u5B89\u88C5\uFF09`;
              O(i, {
                type: "success"
              }), q("created", d.data), z.value = false;
            } catch (t) {
              N.value = Z(t, "\u538B\u7F29\u5305\u89E3\u538B\u5EFA\u670D\u5931\u8D25");
            } finally {
              n.value = false;
            }
          }
        });
      }
      return te(() => K.visible, (r) => {
        r && ne();
      }), (r, t) => {
        const d = m("el-upload"), i = m("el-progress"), k = m("el-alert"), b = m("el-tag"), B = m("el-switch"), Y = m("el-radio-button"), ve = m("el-radio-group"), v = m("el-form-item"), V = m("el-input"), w = m("el-col"), R = m("el-row"), L = m("el-button"), ee = m("el-input-number"), fe = m("el-form"), be = m("el-drawer");
        return p(), y(be, {
          modelValue: z.value,
          "onUpdate:modelValue": t[19] || (t[19] = (l) => z.value = l),
          title: "\u4E0A\u4F20\u538B\u7F29\u5305\u4E00\u952E\u5EFA\u670D",
          size: "780px",
          "destroy-on-close": ""
        }, {
          default: o(() => [
            s("div", Ee, [
              s("div", Ne, [
                Se,
                a(d, {
                  drag: "",
                  action: "",
                  accept: ".zip",
                  "show-file-list": false,
                  disabled: S.value || n.value,
                  "http-request": ie
                }, {
                  default: o(() => [
                    De
                  ]),
                  _: 1
                }, 8, [
                  "disabled"
                ]),
                S.value || P.value > 0 && P.value < 100 ? (p(), y(i, {
                  key: 0,
                  percentage: P.value,
                  "stroke-width": 8
                }, null, 8, [
                  "percentage"
                ])) : f("", true),
                E.value ? (p(), y(k, {
                  key: 1,
                  type: "error",
                  "show-icon": "",
                  title: E.value,
                  onClose: t[0] || (t[0] = (l) => E.value = "")
                }, null, 8, [
                  "title"
                ])) : f("", true),
                u.value ? (p(), h("div", Te, [
                  s("div", Ce, [
                    s("span", Le, " \u9884\u68C0\u901A\u8FC7\uFF1A" + _(u.value.fileName), 1),
                    a(b, {
                      size: "small",
                      type: "success"
                    }, {
                      default: o(() => [
                        c(_(de(u.value.sizeBytes)) + " \xB7 " + _(u.value.entryCount) + " \u6761\u76EE ", 1)
                      ]),
                      _: 1
                    })
                  ]),
                  s("div", ze, [
                    c(" SHA256\uFF1A"),
                    s("code", Ae, _(u.value.sha256), 1)
                  ]),
                  s("div", Re, [
                    We,
                    (p(true), h(W, null, F(u.value.topLevelEntries.slice(0, 12), (l) => (p(), y(b, {
                      key: l,
                      size: "small",
                      effect: "plain"
                    }, {
                      default: o(() => [
                        c(_(l), 1)
                      ]),
                      _: 2
                    }, 1024))), 128)),
                    u.value.topLevelEntries.length > 12 ? (p(), h("span", Ue, " \u7B49\u5171 " + _(u.value.topLevelEntries.length) + " \u9879 ", 1)) : f("", true)
                  ]),
                  s("div", $e, [
                    s("div", Be, [
                      Me,
                      a(B, {
                        modelValue: e.stripTopLevelDirectory,
                        "onUpdate:modelValue": t[1] || (t[1] = (l) => e.stripTopLevelDirectory = l),
                        disabled: n.value || !u.value.suggestedStripTopLevel
                      }, null, 8, [
                        "modelValue",
                        "disabled"
                      ])
                    ]),
                    s("span", Fe, _(u.value.suggestedStripTopLevel ? `\u68C0\u6D4B\u5230\u552F\u4E00\u9876\u5C42\u76EE\u5F55\u300C${u.value.topLevelEntries[0]}\u300D\uFF0C\u5DF2\u9ED8\u8BA4\u5EFA\u8BAE\u5F00\u542F` : "\u5305\u5185\u65E0\u5355\u4E00\u9876\u5C42\u5305\u88F9\u76EE\u5F55\uFF0C\u65E0\u9700\u5265\u79BB"), 1)
                  ])
                ])) : f("", true)
              ]),
              s("div", Oe, [
                He,
                a(fe, {
                  ref_key: "formRef",
                  ref: D,
                  model: e,
                  rules: se,
                  "label-width": "115px",
                  size: "small"
                }, {
                  default: o(() => [
                    a(v, {
                      label: "\u6258\u7BA1\u6A21\u5F0F",
                      prop: "deployMode"
                    }, {
                      default: o(() => [
                        a(ve, {
                          modelValue: e.deployMode,
                          "onUpdate:modelValue": t[2] || (t[2] = (l) => e.deployMode = l),
                          disabled: n.value
                        }, {
                          default: o(() => [
                            a(Y, {
                              value: "WindowsService"
                            }, {
                              default: o(() => [
                                c(" Windows \u670D\u52A1 (NSSM) ")
                              ]),
                              _: 1
                            }),
                            a(Y, {
                              value: "WebDirectory"
                            }, {
                              default: o(() => [
                                c(" Web / \u76EE\u5F55\u53D1\u5E03 ")
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }, 8, [
                          "modelValue",
                          "disabled"
                        ])
                      ]),
                      _: 1
                    }),
                    !g.value && u.value ? (p(), y(v, {
                      key: 0,
                      label: "\u81EA\u52A8\u8BC6\u522B\u5019\u9009"
                    }, {
                      default: o(() => [
                        s("div", Ke, [
                          $.value.length === 0 ? (p(), h("div", qe, " \u672A\u5728\u538B\u7F29\u5305\u4E2D\u8BC6\u522B\u5230\u5E38\u89C1\u542F\u52A8\u7A0B\u5E8F\uFF0C\u8BF7\u5728\u4E0B\u65B9\u624B\u52A8\u586B\u5199\u4E3B\u7A0B\u5E8F\u8DEF\u5F84\u3002 ")) : f("", true),
                          (p(true), h(W, null, F($.value, (l) => (p(), h("div", {
                            key: A(l),
                            class: xe([
                              "flex items-center justify-between gap-2 px-2.5 py-1.5 rounded border cursor-pointer text-xs transition-colors",
                              C.value === A(l) ? "border-blue-500 bg-blue-50/70 dark:bg-blue-900/30" : "border-gray-200 dark:border-gray-700 hover:border-blue-300"
                            ]),
                            onClick: (_e) => G(l)
                          }, [
                            s("div", Xe, [
                              s("div", Ze, [
                                l.isRecommended ? (p(), y(b, {
                                  key: 0,
                                  size: "small",
                                  type: "success",
                                  effect: "dark"
                                }, {
                                  default: o(() => [
                                    c(" \u63A8\u8350 ")
                                  ]),
                                  _: 1
                                })) : f("", true),
                                a(b, {
                                  size: "small",
                                  type: I(l.kind).type,
                                  effect: "plain"
                                }, {
                                  default: o(() => [
                                    c(_(I(l.kind).label), 1)
                                  ]),
                                  _: 2
                                }, 1032, [
                                  "type"
                                ]),
                                s("code", Ie, _(l.executablePath), 1),
                                l.arguments ? (p(), h("code", Ge, _(l.arguments), 1)) : f("", true)
                              ]),
                              s("div", Qe, _(l.reason), 1)
                            ]),
                            C.value === A(l) ? (p(), y(b, {
                              key: 0,
                              size: "small",
                              type: "primary"
                            }, {
                              default: o(() => [
                                c(" \u5DF2\u9009\u7528 ")
                              ]),
                              _: 1
                            })) : f("", true)
                          ], 10, je))), 128))
                        ])
                      ]),
                      _: 1
                    })) : f("", true),
                    a(R, {
                      gutter: 12
                    }, {
                      default: o(() => [
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u670D\u52A1\u540D",
                              prop: "serviceName"
                            }, {
                              default: o(() => [
                                a(V, {
                                  modelValue: e.serviceName,
                                  "onUpdate:modelValue": t[3] || (t[3] = (l) => e.serviceName = l),
                                  placeholder: "\u4F8B\u5982\uFF1AOrderApi",
                                  disabled: n.value,
                                  clearable: ""
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }),
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u5C55\u793A\u540D\u79F0",
                              prop: "displayName"
                            }, {
                              default: o(() => [
                                a(V, {
                                  modelValue: e.displayName,
                                  "onUpdate:modelValue": t[4] || (t[4] = (l) => e.displayName = l),
                                  placeholder: "\u4F8B\u5982\uFF1A\u8BA2\u5355\u63A5\u53E3\u670D\u52A1",
                                  disabled: n.value,
                                  clearable: ""
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    a(v, {
                      label: g.value ? "\u76EE\u6807\u53D1\u5E03\u76EE\u5F55" : "\u76EE\u6807\u5DE5\u4F5C\u76EE\u5F55",
                      prop: "workDirectory"
                    }, {
                      default: o(() => [
                        a(V, {
                          modelValue: e.workDirectory,
                          "onUpdate:modelValue": t[6] || (t[6] = (l) => e.workDirectory = l),
                          placeholder: "\u5FC5\u987B\u4E3A\u65B0\u5EFA\u76EE\u5F55\u6216\u7A7A\u76EE\u5F55\uFF08\u4F8B\u5982 D:\\Services\\OrderApi\uFF09",
                          disabled: n.value,
                          clearable: ""
                        }, {
                          append: o(() => [
                            a(L, {
                              disabled: n.value,
                              onClick: t[5] || (t[5] = (l) => U.value = true)
                            }, {
                              default: o(() => [
                                c(" \u6D4F\u89C8\u76EE\u5F55 ")
                              ]),
                              _: 1
                            }, 8, [
                              "disabled"
                            ])
                          ]),
                          _: 1
                        }, 8, [
                          "modelValue",
                          "disabled"
                        ]),
                        Je
                      ]),
                      _: 1
                    }, 8, [
                      "label"
                    ]),
                    g.value ? f("", true) : (p(), h(W, {
                      key: 1
                    }, [
                      a(v, {
                        label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
                        prop: "executablePath"
                      }, {
                        default: o(() => [
                          a(V, {
                            modelValue: e.executablePath,
                            "onUpdate:modelValue": t[7] || (t[7] = (l) => e.executablePath = l),
                            placeholder: "\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u6216\u7EDD\u5BF9\u8DEF\u5F84\uFF0C\u5982 OrderApi.exe \u6216 dotnet.exe",
                            disabled: n.value,
                            clearable: ""
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      }),
                      a(v, {
                        label: "\u542F\u52A8\u53C2\u6570",
                        prop: "arguments"
                      }, {
                        default: o(() => [
                          a(V, {
                            modelValue: e.arguments,
                            "onUpdate:modelValue": t[8] || (t[8] = (l) => e.arguments = l),
                            placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982 OrderApi.dll \u6216 --urls http://0.0.0.0:5000",
                            disabled: n.value,
                            clearable: ""
                          }, null, 8, [
                            "modelValue",
                            "disabled"
                          ])
                        ]),
                        _: 1
                      })
                    ], 64)),
                    a(R, {
                      gutter: 12
                    }, {
                      default: o(() => [
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u521D\u59CB\u7248\u672C\u53F7",
                              prop: "currentVersion"
                            }, {
                              default: o(() => [
                                a(V, {
                                  modelValue: e.currentVersion,
                                  "onUpdate:modelValue": t[9] || (t[9] = (l) => e.currentVersion = l),
                                  placeholder: "\u4F8B\u5982 v1.0.0\uFF08\u53EF\u9009\uFF09",
                                  disabled: n.value,
                                  clearable: ""
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }),
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u670D\u52A1\u63CF\u8FF0",
                              prop: "description"
                            }, {
                              default: o(() => [
                                a(V, {
                                  modelValue: e.description,
                                  "onUpdate:modelValue": t[10] || (t[10] = (l) => e.description = l),
                                  placeholder: "\u53EF\u9009",
                                  disabled: n.value,
                                  clearable: ""
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    a(v, {
                      label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
                    }, {
                      default: o(() => [
                        s("div", Ye, [
                          s("div", et, [
                            (p(true), h(W, null, F(e.preservePatterns, (l) => (p(), y(b, {
                              key: l,
                              size: "small",
                              closable: "",
                              onClose: (_e) => pe(l)
                            }, {
                              default: o(() => [
                                c(_(l), 1)
                              ]),
                              _: 2
                            }, 1032, [
                              "onClose"
                            ]))), 128)),
                            e.preservePatterns.length ? f("", true) : (p(), h("span", tt, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                          ]),
                          s("div", lt, [
                            a(V, {
                              modelValue: T.value,
                              "onUpdate:modelValue": t[11] || (t[11] = (l) => T.value = l),
                              placeholder: "\u8865\u5145\u89C4\u5219\u5982 **/*.pfx\uFF0C\u56DE\u8F66\u6DFB\u52A0",
                              disabled: n.value,
                              onKeyup: he(ke(J, [
                                "prevent"
                              ]), [
                                "enter"
                              ])
                            }, null, 8, [
                              "modelValue",
                              "disabled",
                              "onKeyup"
                            ]),
                            a(L, {
                              plain: "",
                              disabled: n.value,
                              onClick: J
                            }, {
                              default: o(() => [
                                c(" \u6DFB\u52A0 ")
                              ]),
                              _: 1
                            }, 8, [
                              "disabled"
                            ]),
                            a(L, {
                              plain: "",
                              disabled: n.value,
                              onClick: ce
                            }, {
                              default: o(() => [
                                c(" \u9ED8\u8BA4 ")
                              ]),
                              _: 1
                            }, 8, [
                              "disabled"
                            ])
                          ])
                        ])
                      ]),
                      _: 1
                    }),
                    g.value ? f("", true) : (p(), y(R, {
                      key: 2,
                      gutter: 12
                    }, {
                      default: o(() => [
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u505C\u670D\u8D85\u65F6(\u79D2)"
                            }, {
                              default: o(() => [
                                a(ee, {
                                  modelValue: e.stopTimeoutSeconds,
                                  "onUpdate:modelValue": t[12] || (t[12] = (l) => e.stopTimeoutSeconds = l),
                                  min: 1,
                                  max: 600,
                                  disabled: n.value,
                                  class: "!w-full"
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }),
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)"
                            }, {
                              default: o(() => [
                                a(ee, {
                                  modelValue: e.healthCheckSeconds,
                                  "onUpdate:modelValue": t[13] || (t[13] = (l) => e.healthCheckSeconds = l),
                                  min: 1,
                                  max: 300,
                                  disabled: n.value,
                                  class: "!w-full"
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    })),
                    a(R, {
                      gutter: 12
                    }, {
                      default: o(() => [
                        a(w, {
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA"
                            }, {
                              default: o(() => [
                                a(B, {
                                  modelValue: e.autoRollbackOnFail,
                                  "onUpdate:modelValue": t[14] || (t[14] = (l) => e.autoRollbackOnFail = l),
                                  disabled: n.value
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }),
                        g.value ? f("", true) : (p(), y(w, {
                          key: 0,
                          span: 12
                        }, {
                          default: o(() => [
                            a(v, {
                              label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7"
                            }, {
                              default: o(() => [
                                a(B, {
                                  modelValue: e.monitorEnabled,
                                  "onUpdate:modelValue": t[15] || (t[15] = (l) => e.monitorEnabled = l),
                                  disabled: n.value
                                }, null, 8, [
                                  "modelValue",
                                  "disabled"
                                ])
                              ]),
                              _: 1
                            })
                          ]),
                          _: 1
                        }))
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }, 8, [
                  "model"
                ]),
                N.value ? (p(), y(k, {
                  key: 0,
                  type: "error",
                  "show-icon": "",
                  title: N.value,
                  onClose: t[16] || (t[16] = (l) => N.value = "")
                }, null, 8, [
                  "title"
                ])) : f("", true),
                s("div", at, [
                  a(L, {
                    disabled: n.value,
                    onClick: t[17] || (t[17] = (l) => z.value = false)
                  }, {
                    default: o(() => [
                      c(" \u53D6\u6D88 ")
                    ]),
                    _: 1
                  }, 8, [
                    "disabled"
                  ]),
                  a(L, {
                    type: "primary",
                    loading: n.value,
                    disabled: !u.value || S.value,
                    onClick: me
                  }, {
                    default: o(() => [
                      c(" \u4E00\u952E\u89E3\u538B\u5E76\u5EFA\u670D ")
                    ]),
                    _: 1
                  }, 8, [
                    "loading",
                    "disabled"
                  ])
                ])
              ])
            ]),
            a(Ve, {
              visible: U.value,
              "onUpdate:visible": t[18] || (t[18] = (l) => U.value = l),
              mode: "directory",
              "initial-path": e.workDirectory,
              onSelect: ue
            }, null, 8, [
              "visible",
              "initial-path"
            ])
          ]),
          _: 1
        }, 8, [
          "modelValue"
        ]);
      };
    }
  });
}));
export {
  dt as _,
  __tla
};
