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
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as pe, q as g, v as I, r as p, o as d, h as P, i as r, f as s, b as t, g as i, U as y, V as h, c as w, S as me, Q as F, R as X, aQ as ve, T as fe, aA as L, a1 as _e, a2 as ge, _ as be, __tla as __tla_0 } from "./index-CDYRLFwy.js";
import { _ as ye, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-D8pxWWky.js";
import { _ as he, __tla as __tla_2 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-C4PAQvOR.js";
import { k as xe, D as we, __tla as __tla_3 } from "./service-X13EO_ZV.js";
import { __tla as __tla_4 } from "./config-DrMPLLom.js";
let at;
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
  })(),
  (() => {
    try {
      return __tla_3;
    } catch (e) {
    }
  })(),
  (() => {
    try {
      return __tla_4;
    } catch (e) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let C, Ve, ke, Pe, Se, De, Ee, Ce, $e, Ne, Ie, Ue, Re, Te, Ae, ze, Me, We, Fe, Le, Oe, He, Be, qe, Ke, Xe, Ze, je, Ge, Qe;
  C = (S) => (_e("data-v-4522e5c2"), S = S(), ge(), S);
  Ve = {
    class: "form-section"
  };
  ke = C(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "\u57FA\u7840\u4FE1\u606F"),
    s("span", {
      class: "section-sub"
    }, "\u9009\u62E9\u6258\u7BA1\u6A21\u5F0F\u4E0E\u57FA\u7840\u6807\u8BC6")
  ], -1));
  Pe = {
    class: "text-xs text-gray-400 ml-3"
  };
  Se = {
    class: "inline-flex items-center gap-1"
  };
  De = C(() => s("span", null, "\u670D\u52A1\u540D", -1));
  Ee = C(() => s("span", {
    class: "help-dot"
  }, "?", -1));
  Ce = {
    class: "form-section"
  };
  $e = {
    class: "section-header"
  };
  Ne = {
    class: "section-title"
  };
  Ie = {
    class: "section-sub"
  };
  Ue = {
    class: "w-full flex flex-col gap-2"
  };
  Re = {
    class: "flex gap-2"
  };
  Te = {
    key: 0,
    class: "rounded border border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/60 p-2.5 text-xs flex flex-col gap-2"
  };
  Ae = {
    key: 0,
    class: "flex flex-col gap-1.5 max-h-[168px] overflow-auto"
  };
  ze = [
    "onClick"
  ];
  Me = {
    class: "min-w-0 flex-1"
  };
  We = {
    class: "flex flex-wrap items-center gap-1.5"
  };
  Fe = {
    class: "font-mono font-medium truncate"
  };
  Le = {
    key: 1,
    class: "font-mono text-blue-600 dark:text-blue-400 truncate"
  };
  Oe = {
    class: "text-[11px] text-gray-400 mt-0.5 truncate"
  };
  He = C(() => s("div", {
    class: "text-xs text-gray-400 pl-[108px] -mt-2"
  }, [
    i(" \u7559\u7A7A\u65F6\u81EA\u52A8\u843D\u76D8\u5230 "),
    s("code", {
      class: "font-mono"
    }, "<\u5DE5\u4F5C\u76EE\u5F55>\\logs\\stdout.log"),
    i(" \u4E0E "),
    s("code", {
      class: "font-mono"
    }, "stderr.log"),
    i("\uFF08\u9ED8\u8BA4\u5F00\u542F 10MB \u8F6E\u8F6C\uFF09\u3002 ")
  ], -1));
  Be = {
    class: "form-section mb-0"
  };
  qe = C(() => s("div", {
    class: "section-header"
  }, [
    s("span", {
      class: "section-title"
    }, "\u5347\u7EA7\u4FDD\u62A4\u4E0E\u8FD0\u884C\u7B56\u7565"),
    s("span", {
      class: "section-sub"
    }, "\u4FDD\u62A4\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\uFF08\u5982 .pfx \u8BC1\u4E66\u3001\u914D\u7F6E\u4E0E\u6570\u636E\u76EE\u5F55\uFF09\u4E0D\u88AB\u66FF\u6362\u6216\u5220\u9664")
  ], -1));
  Ke = {
    class: "w-full"
  };
  Xe = {
    class: "flex flex-wrap items-center gap-2 mb-2"
  };
  Ze = {
    class: "flex flex-wrap gap-1.5 mb-2 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40 min-h-[36px] items-center"
  };
  je = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  Ge = {
    class: "flex gap-2"
  };
  Qe = pe({
    __name: "form",
    props: {
      formInline: {},
      disableServiceName: {
        type: Boolean
      },
      serviceId: {}
    },
    setup(S, { expose: Z }) {
      const U = S, V = g(), l = g(U.formInline), $ = g(""), R = g(false), T = g(false), N = g("directory"), m = I(() => l.value.deployMode === "WebDirectory"), A = g(false), v = g([]), b = g(""), D = g("info"), j = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/, G = /^[A-Za-z]:[\\/]/, Q = /^\\\\[^\\]+\\[^\\]+/;
      function z(o) {
        for (let e = 0; e < o.length; e++) {
          const n = o.charCodeAt(e);
          if (n <= 31 || n === 127) return true;
        }
        return false;
      }
      function M(o, e) {
        return (n, c, u) => {
          const k = c != null ? c : "";
          if (!k.trim()) {
            if (e) {
              u(new Error(`\u8BF7\u8F93\u5165\u6216\u9009\u62E9${o}`));
              return;
            }
            if (z(k)) {
              u(new Error(`${o}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
              return;
            }
            u();
            return;
          }
          if (z(k)) {
            u(new Error(`${o}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
            return;
          }
          if (k.includes('"')) {
            u(new Error(`${o}\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")`));
            return;
          }
          u();
        };
      }
      const J = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Windows \u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            validator: (o, e, n) => {
              const c = (e != null ? e : "").trim();
              if (!c) {
                n();
                return;
              }
              if (!j.test(c) || c.includes("..")) {
                n(new Error("\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u957F\u5EA6 2~64 \u4F4D\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)"));
                return;
              }
              n();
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
            message: "\u8BF7\u9009\u62E9\u6216\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55",
            trigger: "blur"
          },
          {
            validator: (o, e, n) => {
              const c = e != null ? e : "";
              if (!c.trim()) {
                n(new Error("\u8BF7\u9009\u62E9\u6216\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55"));
                return;
              }
              if (z(c)) {
                n(new Error("\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const u = c.trim();
              if (u.includes('"')) {
                n(new Error('\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              if (!G.test(u) && !Q.test(u)) {
                n(new Error("\u5DE5\u4F5C\u76EE\u5F55\u5FC5\u987B\u4E3A Windows \u7EDD\u5BF9\u8DEF\u5F84\uFF08\u4F8B\u5982 D:\\Apps\\MyService\uFF09"));
                return;
              }
              n();
            },
            trigger: "blur"
          }
        ],
        executablePath: [
          {
            validator: (o, e, n) => {
              if (m.value) {
                n();
                return;
              }
              M("\u4E3B\u7A0B\u5E8F\u8DEF\u5F84", true)(o, e, n);
            },
            trigger: "blur"
          }
        ],
        stdoutLogPath: [
          {
            validator: M("\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stderrLogPath: [
          {
            validator: M("\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stopTimeoutSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u505C\u670D\u8D85\u65F6\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 600,
            message: "\u505C\u670D\u8D85\u65F6\u8303\u56F4 1 ~ 600 \u79D2",
            trigger: "blur"
          }
        ],
        healthCheckSeconds: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u5065\u5EB7\u89C2\u5BDF\u79D2\u6570",
            trigger: "blur"
          },
          {
            type: "number",
            min: 1,
            max: 300,
            message: "\u5065\u5EB7\u89C2\u5BDF\u65F6\u95F4\u8303\u56F4 1 ~ 300 \u79D2",
            trigger: "blur"
          }
        ]
      }, Y = I(() => `${(l.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stdout.log`), ee = I(() => `${(l.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stderr.log`), te = I(() => {
        var _a, _b, _c;
        if (N.value === "directory") return ((_a = l.value.workDirectory) == null ? void 0 : _a.trim()) || "";
        if ((_b = l.value.workDirectory) == null ? void 0 : _b.trim()) return l.value.workDirectory.trim();
        const o = ((_c = l.value.executablePath) == null ? void 0 : _c.trim()) || "", e = Math.max(o.lastIndexOf("\\"), o.lastIndexOf("/"));
        return e > 0 ? o.slice(0, e) : "";
      });
      function O(o) {
        N.value = o, T.value = true;
      }
      function le(o) {
        var _a, _b, _c, _d;
        if (N.value === "directory") l.value.workDirectory = o, v.value = [], b.value = "", (_a = V.value) == null ? void 0 : _a.clearValidate("workDirectory");
        else if (l.value.executablePath = o, (_b = V.value) == null ? void 0 : _b.clearValidate("executablePath"), !((_c = l.value.workDirectory) == null ? void 0 : _c.trim())) {
          const e = Math.max(o.lastIndexOf("\\"), o.lastIndexOf("/"));
          if (e > 0) {
            const n = o.slice(0, e);
            l.value.workDirectory = /^[A-Za-z]:$/.test(n) ? `${n}\\` : n, (_d = V.value) == null ? void 0 : _d.clearValidate("workDirectory");
          }
        }
      }
      function H(o) {
        return o === "DotNetAppHost" ? {
          label: ".NET AppHost",
          type: "success"
        } : o === "DotNetDll" ? {
          label: ".NET DLL",
          type: "primary"
        } : {
          label: "Native EXE",
          type: "info"
        };
      }
      function ae(o) {
        var _a;
        l.value.executablePath = o.executablePath, l.value.arguments = o.arguments || "", (_a = V.value) == null ? void 0 : _a.clearValidate("executablePath"), L(`\u5DF2\u586B\u5165\u542F\u52A8\u7A0B\u5E8F\uFF1A${o.executablePath}${o.arguments ? ` ${o.arguments}` : ""}`, {
          type: "success"
        });
      }
      function re() {
        return __async(this, null, function* () {
          var _a, _b, _c, _d, _e2, _f;
          const o = (_a = l.value.workDirectory) == null ? void 0 : _a.trim();
          if (!o) {
            L("\u8BF7\u5148\u9009\u62E9\u6216\u586B\u5199\u300C\u5DE5\u4F5C\u76EE\u5F55\u300D\u540E\u518D\u81EA\u52A8\u8BC6\u522B\u542F\u52A8\u7A0B\u5E8F", {
              type: "warning"
            });
            return;
          }
          A.value = true, b.value = "";
          try {
            const n = (yield xe(o)).data;
            if (!n.directoryExists) {
              v.value = [], D.value = "warning", b.value = `\u76EE\u5F55\u4E0D\u5B58\u5728\uFF1A${n.workDirectory}`;
              return;
            }
            if (v.value = n.candidates || [], v.value.length === 0) {
              D.value = "warning", b.value = `\u5DF2\u626B\u63CF ${n.scannedFileCount} \u4E2A\u6587\u4EF6\uFF0C\u672A\u8BC6\u522B\u5230\u5E38\u89C1\u53EF\u6267\u884C\u7A0B\u5E8F\uFF0C\u8BF7\u624B\u52A8\u586B\u5199\u6216\u9009\u62E9\u4E3B\u7A0B\u5E8F\u3002`;
              return;
            }
            D.value = "success";
            const c = n.isTruncated ? "\uFF08\u5DF2\u8FBE 2000 \u6587\u4EF6\u626B\u63CF\u4E0A\u9650\uFF0C\u4EC5\u5C55\u793A\u524D\u5E8F\u5019\u9009\uFF09" : "";
            b.value = `\u5DF2\u626B\u63CF ${n.scannedFileCount} \u4E2A\u6587\u4EF6\uFF0C\u8BC6\u522B\u5230 ${v.value.length} \u4E2A\u5019\u9009\u542F\u52A8\u7A0B\u5E8F${c}\uFF0C\u70B9\u51FB\u4E0B\u65B9\u6761\u76EE\u5373\u53EF\u4E00\u952E\u586B\u5145\u3002`;
          } catch (e) {
            v.value = [], D.value = "warning", b.value = ((_d = (_c = (_b = e == null ? void 0 : e.response) == null ? void 0 : _b.data) == null ? void 0 : _c.error) == null ? void 0 : _d.message) || ((_f = (_e2 = e == null ? void 0 : e.response) == null ? void 0 : _e2.data) == null ? void 0 : _f.message) || (e == null ? void 0 : e.message) || "\u626B\u63CF\u5DE5\u4F5C\u76EE\u5F55\u5931\u8D25";
          } finally {
            A.value = false;
          }
        });
      }
      function B() {
        const o = $.value.trim();
        o && (l.value.preservePatterns.includes(o) || l.value.preservePatterns.push(o), $.value = "");
      }
      function oe(o) {
        l.value.preservePatterns = l.value.preservePatterns.filter((e) => e !== o);
      }
      function se() {
        l.value.preservePatterns = [
          ...we
        ];
      }
      function ne() {
        var _a;
        if (!U.serviceId && !((_a = l.value.workDirectory) == null ? void 0 : _a.trim())) {
          L("\u8BF7\u5148\u9009\u62E9\u6216\u586B\u5199\u300C\u5DE5\u4F5C\u76EE\u5F55\u300D\uFF0C\u518D\u4ECE\u7A0B\u5E8F\u76EE\u5F55\u4E2D\u9009\u62E9\u4E0D\u66FF\u6362\u7684\u6587\u4EF6\u6216\u6587\u4EF6\u5939", {
            type: "warning"
          });
          return;
        }
        R.value = true;
      }
      function ue(o) {
        l.value.preservePatterns = o;
      }
      function ie() {
        return V.value;
      }
      return Z({
        getRef: ie
      }), (o, e) => {
        const n = p("el-radio-button"), c = p("el-radio-group"), u = p("el-form-item"), k = p("el-tooltip"), f = p("el-input"), _ = p("el-col"), E = p("el-row"), x = p("el-button"), W = p("el-tag"), q = p("el-input-number"), K = p("el-switch"), de = p("el-form");
        return d(), P(de, {
          ref_key: "ruleFormRef",
          ref: V,
          model: l.value,
          rules: J,
          "label-width": "108px",
          class: "keeper-service-form"
        }, {
          default: r(() => [
            s("div", Ve, [
              ke,
              t(u, {
                label: "\u6258\u7BA1\u6A21\u5F0F",
                prop: "deployMode"
              }, {
                default: r(() => [
                  t(c, {
                    modelValue: l.value.deployMode,
                    "onUpdate:modelValue": e[0] || (e[0] = (a) => l.value.deployMode = a),
                    disabled: o.disableServiceName
                  }, {
                    default: r(() => [
                      t(n, {
                        value: "WindowsService"
                      }, {
                        default: r(() => [
                          i(" Windows \u670D\u52A1 (NSSM) ")
                        ]),
                        _: 1
                      }),
                      t(n, {
                        value: "WebDirectory"
                      }, {
                        default: r(() => [
                          i(" Web / \u76EE\u5F55\u53D1\u5E03 (\u4EC5\u66FF\u6362\u6587\u4EF6) ")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue",
                    "disabled"
                  ]),
                  s("span", Pe, y(m.value ? "\u9002\u7528\u4E8E\u524D\u7AEF\u9759\u6001\u7AD9\u70B9 / IIS / Nginx \u76EE\u5F55\uFF0C\u53D1\u5E03\u65F6\u4EC5\u5907\u4EFD\u5E76\u66FF\u6362\u6587\u4EF6\uFF0C\u65E0\u9700\u542F\u505C\u670D\u52A1" : "\u57FA\u4E8E NSSM \u6258\u7BA1\u540E\u53F0\u7A0B\u5E8F\uFF0C\u652F\u6301\u5B89\u88C5\u3001\u542F\u505C\u3001\u76D1\u63A7\u4E0E\u5B8C\u6574\u5347\u7EA7"), 1)
                ]),
                _: 1
              }),
              t(E, {
                gutter: 16
              }, {
                default: r(() => [
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        prop: "serviceName"
                      }, {
                        label: r(() => [
                          s("span", Se, [
                            De,
                            t(k, {
                              content: "2~64 \u4F4D\uFF0C\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)\uFF1B\u5DF2\u5B89\u88C5\u670D\u52A1\u4E0D\u53EF\u6539\u540D",
                              placement: "top"
                            }, {
                              default: r(() => [
                                Ee
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          t(f, {
                            modelValue: l.value.serviceName,
                            "onUpdate:modelValue": e[1] || (e[1] = (a) => l.value.serviceName = a),
                            placeholder: "\u4F8B\u5982\uFF1ASatelliteIoT",
                            disabled: o.disableServiceName,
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
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u5C55\u793A\u540D\u79F0",
                        prop: "displayName"
                      }, {
                        default: r(() => [
                          t(f, {
                            modelValue: l.value.displayName,
                            "onUpdate:modelValue": e[2] || (e[2] = (a) => l.value.displayName = a),
                            placeholder: "\u4F8B\u5982\uFF1A\u536B\u661F\u7269\u8054\u7F51\u5E73\u53F0\u670D\u52A1",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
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
              t(E, {
                gutter: 16
              }, {
                default: r(() => [
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u5F53\u524D\u7248\u672C",
                        prop: "currentVersion"
                      }, {
                        default: r(() => [
                          t(f, {
                            modelValue: l.value.currentVersion,
                            "onUpdate:modelValue": e[3] || (e[3] = (a) => l.value.currentVersion = a),
                            placeholder: "\u4F8B\u5982\uFF1Av1.0.0\uFF08\u53EF\u9009\uFF09",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u670D\u52A1\u63CF\u8FF0",
                        prop: "description"
                      }, {
                        default: r(() => [
                          t(f, {
                            modelValue: l.value.description,
                            "onUpdate:modelValue": e[4] || (e[4] = (a) => l.value.description = a),
                            placeholder: "\u7B80\u8FF0\u8BE5\u670D\u52A1\u804C\u8D23\uFF08\u53EF\u9009\uFF09",
                            clearable: ""
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  })
                ]),
                _: 1
              })
            ]),
            s("div", Ce, [
              s("div", $e, [
                s("span", Ne, y(m.value ? "\u53D1\u5E03\u76EE\u5F55\u914D\u7F6E" : "\u8FDB\u7A0B\u4E0E\u8DEF\u5F84\u914D\u7F6E"), 1),
                s("span", Ie, y(m.value ? "\u9009\u62E9\u9700\u8981\u53D1\u5E03\u66FF\u6362\u6587\u4EF6\u7684\u76EE\u6807\u76EE\u5F55" : "\u652F\u6301\u76F4\u63A5\u6D4F\u89C8\u670D\u52A1\u5668\u76EE\u5F55\u5E76\u9009\u62E9\u53EF\u6267\u884C\u7A0B\u5E8F"), 1)
              ]),
              t(u, {
                label: m.value ? "\u76EE\u6807\u53D1\u5E03\u76EE\u5F55" : "\u5DE5\u4F5C\u76EE\u5F55",
                prop: "workDirectory"
              }, {
                default: r(() => [
                  s("div", Ue, [
                    s("div", Re, [
                      t(f, {
                        modelValue: l.value.workDirectory,
                        "onUpdate:modelValue": e[6] || (e[6] = (a) => l.value.workDirectory = a),
                        placeholder: m.value ? "\u4F8B\u5982\uFF1AD:\\WebSites\\MyPortal" : "\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT",
                        clearable: "",
                        class: "flex-1"
                      }, {
                        append: r(() => [
                          t(x, {
                            onClick: e[5] || (e[5] = (a) => O("directory"))
                          }, {
                            default: r(() => [
                              i(" \u9009\u62E9\u76EE\u5F55 ")
                            ]),
                            _: 1
                          })
                        ]),
                        _: 1
                      }, 8, [
                        "modelValue",
                        "placeholder"
                      ]),
                      m.value ? h("", true) : (d(), P(x, {
                        key: 0,
                        type: "primary",
                        plain: "",
                        loading: A.value,
                        onClick: re
                      }, {
                        default: r(() => [
                          i(" \u81EA\u52A8\u8BC6\u522B\u542F\u52A8\u7A0B\u5E8F ")
                        ]),
                        _: 1
                      }, 8, [
                        "loading"
                      ]))
                    ]),
                    !m.value && (b.value || v.value.length > 0) ? (d(), w("div", Te, [
                      s("div", {
                        class: me([
                          "flex items-center justify-between gap-2",
                          D.value === "success" ? "text-green-600 dark:text-green-400" : "text-amber-600 dark:text-amber-400"
                        ])
                      }, [
                        s("span", null, y(b.value), 1),
                        t(x, {
                          link: "",
                          size: "small",
                          type: "info",
                          onClick: e[7] || (e[7] = (a) => {
                            v.value = [], b.value = "";
                          })
                        }, {
                          default: r(() => [
                            i(" \u6536\u8D77 ")
                          ]),
                          _: 1
                        })
                      ], 2),
                      v.value.length > 0 ? (d(), w("div", Ae, [
                        (d(true), w(F, null, X(v.value, (a) => (d(), w("div", {
                          key: `${a.kind}:${a.relativePath}`,
                          class: "flex items-center justify-between gap-2 px-2.5 py-1.5 rounded border border-gray-200 dark:border-gray-700 hover:border-blue-400 hover:bg-blue-50/50 dark:hover:bg-blue-900/20 cursor-pointer transition-colors",
                          onClick: (ce) => ae(a)
                        }, [
                          s("div", Me, [
                            s("div", We, [
                              a.isRecommended ? (d(), P(W, {
                                key: 0,
                                size: "small",
                                type: "success",
                                effect: "dark"
                              }, {
                                default: r(() => [
                                  i(" \u63A8\u8350 ")
                                ]),
                                _: 1
                              })) : h("", true),
                              t(W, {
                                size: "small",
                                type: H(a.kind).type,
                                effect: "plain"
                              }, {
                                default: r(() => [
                                  i(y(H(a.kind).label), 1)
                                ]),
                                _: 2
                              }, 1032, [
                                "type"
                              ]),
                              s("code", Fe, y(a.executablePath), 1),
                              a.arguments ? (d(), w("code", Le, y(a.arguments), 1)) : h("", true)
                            ]),
                            s("div", Oe, y(a.reason), 1)
                          ]),
                          t(x, {
                            link: "",
                            type: "primary",
                            size: "small"
                          }, {
                            default: r(() => [
                              i("\u586B\u5165")
                            ]),
                            _: 1
                          })
                        ], 8, ze))), 128))
                      ])) : h("", true)
                    ])) : h("", true)
                  ])
                ]),
                _: 1
              }, 8, [
                "label"
              ]),
              m.value ? h("", true) : (d(), w(F, {
                key: 0
              }, [
                t(u, {
                  label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
                  prop: "executablePath"
                }, {
                  default: r(() => [
                    t(f, {
                      modelValue: l.value.executablePath,
                      "onUpdate:modelValue": e[9] || (e[9] = (a) => l.value.executablePath = a),
                      placeholder: "\u7EDD\u5BF9\u8DEF\u5F84\u6216\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT\\App.exe",
                      clearable: ""
                    }, {
                      append: r(() => [
                        t(x, {
                          onClick: e[8] || (e[8] = (a) => O("executable"))
                        }, {
                          default: r(() => [
                            i(" \u9009\u62E9\u7A0B\u5E8F ")
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                t(u, {
                  label: "\u542F\u52A8\u53C2\u6570",
                  prop: "arguments"
                }, {
                  default: r(() => [
                    t(f, {
                      modelValue: l.value.arguments,
                      "onUpdate:modelValue": e[10] || (e[10] = (a) => l.value.arguments = a),
                      placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982\uFF1A--urls http://0.0.0.0:5000",
                      clearable: ""
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                t(E, {
                  gutter: 16
                }, {
                  default: r(() => [
                    t(_, {
                      span: 12
                    }, {
                      default: r(() => [
                        t(u, {
                          label: "\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7",
                          prop: "stdoutLogPath"
                        }, {
                          default: r(() => [
                            t(f, {
                              modelValue: l.value.stdoutLogPath,
                              "onUpdate:modelValue": e[11] || (e[11] = (a) => l.value.stdoutLogPath = a),
                              placeholder: `\u9ED8\u8BA4\uFF1A${Y.value}`,
                              clearable: ""
                            }, null, 8, [
                              "modelValue",
                              "placeholder"
                            ])
                          ]),
                          _: 1
                        })
                      ]),
                      _: 1
                    }),
                    t(_, {
                      span: 12
                    }, {
                      default: r(() => [
                        t(u, {
                          label: "\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7",
                          prop: "stderrLogPath"
                        }, {
                          default: r(() => [
                            t(f, {
                              modelValue: l.value.stderrLogPath,
                              "onUpdate:modelValue": e[12] || (e[12] = (a) => l.value.stderrLogPath = a),
                              placeholder: `\u9ED8\u8BA4\uFF1A${ee.value}`,
                              clearable: ""
                            }, null, 8, [
                              "modelValue",
                              "placeholder"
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
                He
              ], 64))
            ]),
            s("div", Be, [
              qe,
              t(u, {
                label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
              }, {
                default: r(() => [
                  s("div", Ke, [
                    s("div", Xe, [
                      t(x, {
                        size: "small",
                        type: "primary",
                        onClick: ne
                      }, {
                        default: r(() => [
                          i(" \u4ECE\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9 ")
                        ]),
                        _: 1
                      }),
                      t(x, {
                        size: "small",
                        plain: "",
                        onClick: se
                      }, {
                        default: r(() => [
                          i(" \u6062\u590D\u9ED8\u8BA4 ")
                        ]),
                        _: 1
                      })
                    ]),
                    s("div", Ze, [
                      (d(true), w(F, null, X(l.value.preservePatterns, (a) => (d(), P(W, {
                        key: a,
                        size: "small",
                        closable: "",
                        onClose: (ce) => oe(a)
                      }, {
                        default: r(() => [
                          i(y(a), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClose"
                      ]))), 128)),
                      l.value.preservePatterns.length ? h("", true) : (d(), w("span", je, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                    ]),
                    s("div", Ge, [
                      t(f, {
                        modelValue: $.value,
                        "onUpdate:modelValue": e[13] || (e[13] = (a) => $.value = a),
                        size: "small",
                        placeholder: "\u53EF\u9009\uFF1A\u624B\u52A8\u8865\u5145\u901A\u914D\u89C4\u5219\uFF0C\u4F8B\u5982 **/*.pfx\u3001config/*.json\uFF0C\u6309\u56DE\u8F66\u6DFB\u52A0",
                        onKeyup: ve(fe(B, [
                          "prevent"
                        ]), [
                          "enter"
                        ])
                      }, null, 8, [
                        "modelValue",
                        "onKeyup"
                      ]),
                      t(x, {
                        size: "small",
                        plain: "",
                        onClick: B
                      }, {
                        default: r(() => [
                          i(" \u6DFB\u52A0 ")
                        ]),
                        _: 1
                      })
                    ])
                  ])
                ]),
                _: 1
              }),
              m.value ? h("", true) : (d(), P(E, {
                key: 0,
                gutter: 16
              }, {
                default: r(() => [
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u505C\u670D\u8D85\u65F6(\u79D2)",
                        prop: "stopTimeoutSeconds"
                      }, {
                        default: r(() => [
                          t(q, {
                            modelValue: l.value.stopTimeoutSeconds,
                            "onUpdate:modelValue": e[14] || (e[14] = (a) => l.value.stopTimeoutSeconds = a),
                            min: 1,
                            max: 600,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)",
                        prop: "healthCheckSeconds"
                      }, {
                        default: r(() => [
                          t(q, {
                            modelValue: l.value.healthCheckSeconds,
                            "onUpdate:modelValue": e[15] || (e[15] = (a) => l.value.healthCheckSeconds = a),
                            min: 1,
                            max: 300,
                            "controls-position": "right",
                            class: "!w-full"
                          }, null, 8, [
                            "modelValue"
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
              t(E, {
                gutter: 16
              }, {
                default: r(() => [
                  t(_, {
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA",
                        prop: "autoRollbackOnFail",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          t(K, {
                            modelValue: l.value.autoRollbackOnFail,
                            "onUpdate:modelValue": e[16] || (e[16] = (a) => l.value.autoRollbackOnFail = a),
                            "inline-prompt": "",
                            "active-text": "\u5F00\u542F",
                            "inactive-text": "\u5173\u95ED"
                          }, null, 8, [
                            "modelValue"
                          ])
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }),
                  m.value ? h("", true) : (d(), P(_, {
                    key: 0,
                    span: 12
                  }, {
                    default: r(() => [
                      t(u, {
                        label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7",
                        prop: "monitorEnabled",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          t(K, {
                            modelValue: l.value.monitorEnabled,
                            "onUpdate:modelValue": e[17] || (e[17] = (a) => l.value.monitorEnabled = a),
                            "inline-prompt": "",
                            "active-text": "\u5F00\u542F",
                            "inactive-text": "\u5173\u95ED"
                          }, null, 8, [
                            "modelValue"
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
            t(he, {
              visible: T.value,
              "onUpdate:visible": e[18] || (e[18] = (a) => T.value = a),
              mode: N.value,
              "initial-path": te.value,
              onSelect: le
            }, null, 8, [
              "visible",
              "mode",
              "initial-path"
            ]),
            t(ye, {
              visible: R.value,
              "onUpdate:visible": e[19] || (e[19] = (a) => R.value = a),
              "service-id": U.serviceId,
              "work-directory": l.value.workDirectory,
              "model-value": l.value.preservePatterns,
              onConfirm: ue
            }, null, 8, [
              "visible",
              "service-id",
              "work-directory",
              "model-value"
            ])
          ]),
          _: 1
        }, 8, [
          "model"
        ]);
      };
    }
  });
  at = be(Qe, [
    [
      "__scopeId",
      "data-v-4522e5c2"
    ]
  ]);
}));
export {
  __tla,
  at as default
};
