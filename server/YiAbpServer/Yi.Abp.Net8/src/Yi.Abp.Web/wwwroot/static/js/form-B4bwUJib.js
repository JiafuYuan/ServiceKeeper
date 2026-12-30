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
import { d as te, q as b, v as S, r as i, o as f, h as k, i as r, f as u, b as l, g as p, U as D, c as $, Q as O, V as E, R as re, aQ as oe, T as ae, aA as se, a1 as ne, a2 as ue, _ as ie, __tla as __tla_0 } from "./index-CgKz9MIP.js";
import { _ as de, __tla as __tla_1 } from "./PreservePickerDialog.vue_vue_type_script_setup_true_lang-Bqq0Y-VW.js";
import { _ as pe, __tla as __tla_2 } from "./HostPathPickerDialog.vue_vue_type_script_setup_true_lang-A-yr5bAB.js";
import { D as me, __tla as __tla_3 } from "./service-BvDYF1k6.js";
import { __tla as __tla_4 } from "./config-Bp_cUc18.js";
let We;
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
  let w, ce, ve, fe, _e, be, ge, Ve, he, ye, we, xe, Pe, Se, ke, De, Ee, Ce, Ie, Ne;
  w = (g) => (ne("data-v-b18bbd57"), g = g(), ue(), g);
  ce = {
    class: "form-section"
  };
  ve = w(() => u("div", {
    class: "section-header"
  }, [
    u("span", {
      class: "section-title"
    }, "\u57FA\u7840\u4FE1\u606F"),
    u("span", {
      class: "section-sub"
    }, "\u9009\u62E9\u6258\u7BA1\u6A21\u5F0F\u4E0E\u57FA\u7840\u6807\u8BC6")
  ], -1));
  fe = {
    class: "text-xs text-gray-400 ml-3"
  };
  _e = {
    class: "inline-flex items-center gap-1"
  };
  be = w(() => u("span", null, "\u670D\u52A1\u540D", -1));
  ge = w(() => u("span", {
    class: "help-dot"
  }, "?", -1));
  Ve = {
    class: "form-section"
  };
  he = {
    class: "section-header"
  };
  ye = {
    class: "section-title"
  };
  we = {
    class: "section-sub"
  };
  xe = w(() => u("div", {
    class: "text-xs text-gray-400 pl-[108px] -mt-2"
  }, [
    p(" \u7559\u7A7A\u65F6\u81EA\u52A8\u843D\u76D8\u5230 "),
    u("code", {
      class: "font-mono"
    }, "<\u5DE5\u4F5C\u76EE\u5F55>\\logs\\stdout.log"),
    p(" \u4E0E "),
    u("code", {
      class: "font-mono"
    }, "stderr.log"),
    p("\uFF08\u9ED8\u8BA4\u5F00\u542F 10MB \u8F6E\u8F6C\uFF09\u3002 ")
  ], -1));
  Pe = {
    class: "form-section mb-0"
  };
  Se = w(() => u("div", {
    class: "section-header"
  }, [
    u("span", {
      class: "section-title"
    }, "\u5347\u7EA7\u4FDD\u62A4\u4E0E\u8FD0\u884C\u7B56\u7565"),
    u("span", {
      class: "section-sub"
    }, "\u4FDD\u62A4\u7EBF\u4E0A\u72EC\u6709\u6587\u4EF6\uFF08\u5982 .pfx \u8BC1\u4E66\u3001\u914D\u7F6E\u4E0E\u6570\u636E\u76EE\u5F55\uFF09\u4E0D\u88AB\u66FF\u6362\u6216\u5220\u9664")
  ], -1));
  ke = {
    class: "w-full"
  };
  De = {
    class: "flex flex-wrap items-center gap-2 mb-2"
  };
  Ee = {
    class: "flex flex-wrap gap-1.5 mb-2 p-2 rounded border border-dashed border-gray-200 dark:border-gray-700 bg-white dark:bg-gray-900/40 min-h-[36px] items-center"
  };
  Ce = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  Ie = {
    class: "flex gap-2"
  };
  Ne = te({
    __name: "form",
    props: {
      formInline: {},
      disableServiceName: {
        type: Boolean
      },
      serviceId: {}
    },
    setup(g, { expose: z }) {
      const C = g, V = b(), t = b(C.formInline), x = b(""), I = b(false), N = b(false), P = b("directory"), v = S(() => t.value.deployMode === "WebDirectory"), F = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/, B = /^[A-Za-z]:[\\/]/, L = /^\\\\[^\\]+\\[^\\]+/;
      function U(a) {
        for (let e = 0; e < a.length; e++) {
          const n = a.charCodeAt(e);
          if (n <= 31 || n === 127) return true;
        }
        return false;
      }
      function R(a, e) {
        return (n, d, s) => {
          const _ = d != null ? d : "";
          if (!_.trim()) {
            if (e) {
              s(new Error(`\u8BF7\u8F93\u5165\u6216\u9009\u62E9${a}`));
              return;
            }
            if (U(_)) {
              s(new Error(`${a}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
              return;
            }
            s();
            return;
          }
          if (U(_)) {
            s(new Error(`${a}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
            return;
          }
          if (_.includes('"')) {
            s(new Error(`${a}\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")`));
            return;
          }
          s();
        };
      }
      const q = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Windows \u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            validator: (a, e, n) => {
              const d = (e != null ? e : "").trim();
              if (!d) {
                n();
                return;
              }
              if (!F.test(d) || d.includes("..")) {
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
            validator: (a, e, n) => {
              const d = e != null ? e : "";
              if (!d.trim()) {
                n(new Error("\u8BF7\u9009\u62E9\u6216\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55"));
                return;
              }
              if (U(d)) {
                n(new Error("\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const s = d.trim();
              if (s.includes('"')) {
                n(new Error('\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              if (!B.test(s) && !L.test(s)) {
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
            validator: (a, e, n) => {
              if (v.value) {
                n();
                return;
              }
              R("\u4E3B\u7A0B\u5E8F\u8DEF\u5F84", true)(a, e, n);
            },
            trigger: "blur"
          }
        ],
        stdoutLogPath: [
          {
            validator: R("\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stderrLogPath: [
          {
            validator: R("\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7\u8DEF\u5F84", false),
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
      }, H = S(() => `${(t.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stdout.log`), Z = S(() => `${(t.value.workDirectory || "<\u5DE5\u4F5C\u76EE\u5F55>").replace(/[\\/]+$/, "")}\\logs\\stderr.log`), G = S(() => {
        var _a, _b, _c;
        if (P.value === "directory") return ((_a = t.value.workDirectory) == null ? void 0 : _a.trim()) || "";
        if ((_b = t.value.workDirectory) == null ? void 0 : _b.trim()) return t.value.workDirectory.trim();
        const a = ((_c = t.value.executablePath) == null ? void 0 : _c.trim()) || "", e = Math.max(a.lastIndexOf("\\"), a.lastIndexOf("/"));
        return e > 0 ? a.slice(0, e) : "";
      });
      function A(a) {
        P.value = a, N.value = true;
      }
      function K(a) {
        var _a, _b, _c, _d;
        if (P.value === "directory") t.value.workDirectory = a, (_a = V.value) == null ? void 0 : _a.clearValidate("workDirectory");
        else if (t.value.executablePath = a, (_b = V.value) == null ? void 0 : _b.clearValidate("executablePath"), !((_c = t.value.workDirectory) == null ? void 0 : _c.trim())) {
          const e = Math.max(a.lastIndexOf("\\"), a.lastIndexOf("/"));
          if (e > 0) {
            const n = a.slice(0, e);
            t.value.workDirectory = /^[A-Za-z]:$/.test(n) ? `${n}\\` : n, (_d = V.value) == null ? void 0 : _d.clearValidate("workDirectory");
          }
        }
      }
      function M() {
        const a = x.value.trim();
        a && (t.value.preservePatterns.includes(a) || t.value.preservePatterns.push(a), x.value = "");
      }
      function X(a) {
        t.value.preservePatterns = t.value.preservePatterns.filter((e) => e !== a);
      }
      function Q() {
        t.value.preservePatterns = [
          ...me
        ];
      }
      function j() {
        var _a;
        if (!C.serviceId && !((_a = t.value.workDirectory) == null ? void 0 : _a.trim())) {
          se("\u8BF7\u5148\u9009\u62E9\u6216\u586B\u5199\u300C\u5DE5\u4F5C\u76EE\u5F55\u300D\uFF0C\u518D\u4ECE\u7A0B\u5E8F\u76EE\u5F55\u4E2D\u9009\u62E9\u4E0D\u66FF\u6362\u7684\u6587\u4EF6\u6216\u6587\u4EF6\u5939", {
            type: "warning"
          });
          return;
        }
        I.value = true;
      }
      function J(a) {
        t.value.preservePatterns = a;
      }
      function Y() {
        return V.value;
      }
      return z({
        getRef: Y
      }), (a, e) => {
        const n = i("el-radio-button"), d = i("el-radio-group"), s = i("el-form-item"), _ = i("el-tooltip"), m = i("el-input"), c = i("el-col"), h = i("el-row"), y = i("el-button"), ee = i("el-tag"), T = i("el-input-number"), W = i("el-switch"), le = i("el-form");
        return f(), k(le, {
          ref_key: "ruleFormRef",
          ref: V,
          model: t.value,
          rules: q,
          "label-width": "108px",
          class: "keeper-service-form"
        }, {
          default: r(() => [
            u("div", ce, [
              ve,
              l(s, {
                label: "\u6258\u7BA1\u6A21\u5F0F",
                prop: "deployMode"
              }, {
                default: r(() => [
                  l(d, {
                    modelValue: t.value.deployMode,
                    "onUpdate:modelValue": e[0] || (e[0] = (o) => t.value.deployMode = o),
                    disabled: a.disableServiceName
                  }, {
                    default: r(() => [
                      l(n, {
                        value: "WindowsService"
                      }, {
                        default: r(() => [
                          p(" Windows \u670D\u52A1 (NSSM) ")
                        ]),
                        _: 1
                      }),
                      l(n, {
                        value: "WebDirectory"
                      }, {
                        default: r(() => [
                          p(" Web / \u76EE\u5F55\u53D1\u5E03 (\u4EC5\u66FF\u6362\u6587\u4EF6) ")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue",
                    "disabled"
                  ]),
                  u("span", fe, D(v.value ? "\u9002\u7528\u4E8E\u524D\u7AEF\u9759\u6001\u7AD9\u70B9 / IIS / Nginx \u76EE\u5F55\uFF0C\u53D1\u5E03\u65F6\u4EC5\u5907\u4EFD\u5E76\u66FF\u6362\u6587\u4EF6\uFF0C\u65E0\u9700\u542F\u505C\u670D\u52A1" : "\u57FA\u4E8E NSSM \u6258\u7BA1\u540E\u53F0\u7A0B\u5E8F\uFF0C\u652F\u6301\u5B89\u88C5\u3001\u542F\u505C\u3001\u76D1\u63A7\u4E0E\u5B8C\u6574\u5347\u7EA7"), 1)
                ]),
                _: 1
              }),
              l(h, {
                gutter: 16
              }, {
                default: r(() => [
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        prop: "serviceName"
                      }, {
                        label: r(() => [
                          u("span", _e, [
                            be,
                            l(_, {
                              content: "2~64 \u4F4D\uFF0C\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)\uFF1B\u5DF2\u5B89\u88C5\u670D\u52A1\u4E0D\u53EF\u6539\u540D",
                              placement: "top"
                            }, {
                              default: r(() => [
                                ge
                              ]),
                              _: 1
                            })
                          ])
                        ]),
                        default: r(() => [
                          l(m, {
                            modelValue: t.value.serviceName,
                            "onUpdate:modelValue": e[1] || (e[1] = (o) => t.value.serviceName = o),
                            placeholder: "\u4F8B\u5982\uFF1ASatelliteIoT",
                            disabled: a.disableServiceName,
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
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u5C55\u793A\u540D\u79F0",
                        prop: "displayName"
                      }, {
                        default: r(() => [
                          l(m, {
                            modelValue: t.value.displayName,
                            "onUpdate:modelValue": e[2] || (e[2] = (o) => t.value.displayName = o),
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
              l(h, {
                gutter: 16
              }, {
                default: r(() => [
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u5F53\u524D\u7248\u672C",
                        prop: "currentVersion"
                      }, {
                        default: r(() => [
                          l(m, {
                            modelValue: t.value.currentVersion,
                            "onUpdate:modelValue": e[3] || (e[3] = (o) => t.value.currentVersion = o),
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
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u670D\u52A1\u63CF\u8FF0",
                        prop: "description"
                      }, {
                        default: r(() => [
                          l(m, {
                            modelValue: t.value.description,
                            "onUpdate:modelValue": e[4] || (e[4] = (o) => t.value.description = o),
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
            u("div", Ve, [
              u("div", he, [
                u("span", ye, D(v.value ? "\u53D1\u5E03\u76EE\u5F55\u914D\u7F6E" : "\u8FDB\u7A0B\u4E0E\u8DEF\u5F84\u914D\u7F6E"), 1),
                u("span", we, D(v.value ? "\u9009\u62E9\u9700\u8981\u53D1\u5E03\u66FF\u6362\u6587\u4EF6\u7684\u76EE\u6807\u76EE\u5F55" : "\u652F\u6301\u76F4\u63A5\u6D4F\u89C8\u670D\u52A1\u5668\u76EE\u5F55\u5E76\u9009\u62E9\u53EF\u6267\u884C\u7A0B\u5E8F"), 1)
              ]),
              l(s, {
                label: v.value ? "\u76EE\u6807\u53D1\u5E03\u76EE\u5F55" : "\u5DE5\u4F5C\u76EE\u5F55",
                prop: "workDirectory"
              }, {
                default: r(() => [
                  l(m, {
                    modelValue: t.value.workDirectory,
                    "onUpdate:modelValue": e[6] || (e[6] = (o) => t.value.workDirectory = o),
                    placeholder: v.value ? "\u4F8B\u5982\uFF1AD:\\WebSites\\MyPortal" : "\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT",
                    clearable: ""
                  }, {
                    append: r(() => [
                      l(y, {
                        onClick: e[5] || (e[5] = (o) => A("directory"))
                      }, {
                        default: r(() => [
                          p(" \u9009\u62E9\u76EE\u5F55 ")
                        ]),
                        _: 1
                      })
                    ]),
                    _: 1
                  }, 8, [
                    "modelValue",
                    "placeholder"
                  ])
                ]),
                _: 1
              }, 8, [
                "label"
              ]),
              v.value ? E("", true) : (f(), $(O, {
                key: 0
              }, [
                l(s, {
                  label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
                  prop: "executablePath"
                }, {
                  default: r(() => [
                    l(m, {
                      modelValue: t.value.executablePath,
                      "onUpdate:modelValue": e[8] || (e[8] = (o) => t.value.executablePath = o),
                      placeholder: "\u7EDD\u5BF9\u8DEF\u5F84\u6216\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1AD:\\Publish\\SatelliteIoT\\App.exe",
                      clearable: ""
                    }, {
                      append: r(() => [
                        l(y, {
                          onClick: e[7] || (e[7] = (o) => A("executable"))
                        }, {
                          default: r(() => [
                            p(" \u9009\u62E9\u7A0B\u5E8F ")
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
                l(s, {
                  label: "\u542F\u52A8\u53C2\u6570",
                  prop: "arguments"
                }, {
                  default: r(() => [
                    l(m, {
                      modelValue: t.value.arguments,
                      "onUpdate:modelValue": e[9] || (e[9] = (o) => t.value.arguments = o),
                      placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982\uFF1A--urls http://0.0.0.0:5000",
                      clearable: ""
                    }, null, 8, [
                      "modelValue"
                    ])
                  ]),
                  _: 1
                }),
                l(h, {
                  gutter: 16
                }, {
                  default: r(() => [
                    l(c, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(s, {
                          label: "\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7",
                          prop: "stdoutLogPath"
                        }, {
                          default: r(() => [
                            l(m, {
                              modelValue: t.value.stdoutLogPath,
                              "onUpdate:modelValue": e[10] || (e[10] = (o) => t.value.stdoutLogPath = o),
                              placeholder: `\u9ED8\u8BA4\uFF1A${H.value}`,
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
                    l(c, {
                      span: 12
                    }, {
                      default: r(() => [
                        l(s, {
                          label: "\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7",
                          prop: "stderrLogPath"
                        }, {
                          default: r(() => [
                            l(m, {
                              modelValue: t.value.stderrLogPath,
                              "onUpdate:modelValue": e[11] || (e[11] = (o) => t.value.stderrLogPath = o),
                              placeholder: `\u9ED8\u8BA4\uFF1A${Z.value}`,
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
                xe
              ], 64))
            ]),
            u("div", Pe, [
              Se,
              l(s, {
                label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
              }, {
                default: r(() => [
                  u("div", ke, [
                    u("div", De, [
                      l(y, {
                        size: "small",
                        type: "primary",
                        onClick: j
                      }, {
                        default: r(() => [
                          p(" \u4ECE\u7A0B\u5E8F\u76EE\u5F55\u9009\u62E9 ")
                        ]),
                        _: 1
                      }),
                      l(y, {
                        size: "small",
                        plain: "",
                        onClick: Q
                      }, {
                        default: r(() => [
                          p(" \u6062\u590D\u9ED8\u8BA4 ")
                        ]),
                        _: 1
                      })
                    ]),
                    u("div", Ee, [
                      (f(true), $(O, null, re(t.value.preservePatterns, (o) => (f(), k(ee, {
                        key: o,
                        size: "small",
                        closable: "",
                        onClose: (Ue) => X(o)
                      }, {
                        default: r(() => [
                          p(D(o), 1)
                        ]),
                        _: 2
                      }, 1032, [
                        "onClose"
                      ]))), 128)),
                      t.value.preservePatterns.length ? E("", true) : (f(), $("span", Ce, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                    ]),
                    u("div", Ie, [
                      l(m, {
                        modelValue: x.value,
                        "onUpdate:modelValue": e[12] || (e[12] = (o) => x.value = o),
                        size: "small",
                        placeholder: "\u53EF\u9009\uFF1A\u624B\u52A8\u8865\u5145\u901A\u914D\u89C4\u5219\uFF0C\u4F8B\u5982 **/*.pfx\u3001config/*.json\uFF0C\u6309\u56DE\u8F66\u6DFB\u52A0",
                        onKeyup: oe(ae(M, [
                          "prevent"
                        ]), [
                          "enter"
                        ])
                      }, null, 8, [
                        "modelValue",
                        "onKeyup"
                      ]),
                      l(y, {
                        size: "small",
                        plain: "",
                        onClick: M
                      }, {
                        default: r(() => [
                          p(" \u6DFB\u52A0 ")
                        ]),
                        _: 1
                      })
                    ])
                  ])
                ]),
                _: 1
              }),
              v.value ? E("", true) : (f(), k(h, {
                key: 0,
                gutter: 16
              }, {
                default: r(() => [
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u505C\u670D\u8D85\u65F6(\u79D2)",
                        prop: "stopTimeoutSeconds"
                      }, {
                        default: r(() => [
                          l(T, {
                            modelValue: t.value.stopTimeoutSeconds,
                            "onUpdate:modelValue": e[13] || (e[13] = (o) => t.value.stopTimeoutSeconds = o),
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
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)",
                        prop: "healthCheckSeconds"
                      }, {
                        default: r(() => [
                          l(T, {
                            modelValue: t.value.healthCheckSeconds,
                            "onUpdate:modelValue": e[14] || (e[14] = (o) => t.value.healthCheckSeconds = o),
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
              l(h, {
                gutter: 16
              }, {
                default: r(() => [
                  l(c, {
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA",
                        prop: "autoRollbackOnFail",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          l(W, {
                            modelValue: t.value.autoRollbackOnFail,
                            "onUpdate:modelValue": e[15] || (e[15] = (o) => t.value.autoRollbackOnFail = o),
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
                  v.value ? E("", true) : (f(), k(c, {
                    key: 0,
                    span: 12
                  }, {
                    default: r(() => [
                      l(s, {
                        label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7",
                        prop: "monitorEnabled",
                        class: "!mb-0"
                      }, {
                        default: r(() => [
                          l(W, {
                            modelValue: t.value.monitorEnabled,
                            "onUpdate:modelValue": e[16] || (e[16] = (o) => t.value.monitorEnabled = o),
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
            l(pe, {
              visible: N.value,
              "onUpdate:visible": e[17] || (e[17] = (o) => N.value = o),
              mode: P.value,
              "initial-path": G.value,
              onSelect: K
            }, null, 8, [
              "visible",
              "mode",
              "initial-path"
            ]),
            l(de, {
              visible: I.value,
              "onUpdate:visible": e[18] || (e[18] = (o) => I.value = o),
              "service-id": C.serviceId,
              "work-directory": t.value.workDirectory,
              "model-value": t.value.preservePatterns,
              onConfirm: J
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
  We = ie(Ne, [
    [
      "__scopeId",
      "data-v-b18bbd57"
    ]
  ]);
}));
export {
  __tla,
  We as default
};
