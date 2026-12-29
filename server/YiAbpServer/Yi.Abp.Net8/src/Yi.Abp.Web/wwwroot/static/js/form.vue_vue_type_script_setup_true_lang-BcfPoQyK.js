var __async = (__this, __arguments, generator) => {
  return new Promise((resolve, reject) => {
    var fulfilled = (value) => {
      try {
        step(generator.next(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var rejected = (value) => {
      try {
        step(generator.throw(value));
      } catch (e2) {
        reject(e2);
      }
    };
    var step = (x) => x.done ? resolve(x.value) : Promise.resolve(x.value).then(fulfilled, rejected);
    step((generator = generator.apply(__this, __arguments)).next());
  });
};
import { d as L, q as g, v as E, r as i, o as f, h as P, i as r, b as e, g as p, f as m, c as S, Q as M, R as z, U as I, V as H, aQ as G, T as K, __tla as __tla_0 } from "./index-ouWdieYA.js";
import { D as X, __tla as __tla_1 } from "./service-ChNj8MF7.js";
let ae;
let __tla = Promise.all([
  (() => {
    try {
      return __tla_0;
    } catch (e2) {
    }
  })(),
  (() => {
    try {
      return __tla_1;
    } catch (e2) {
    }
  })()
]).then(() => __async(void 0, null, function* () {
  let Z, Q, j, J, Y, ee, le;
  Z = m("div", {
    class: "text-xs text-gray-400 mt-1 leading-4"
  }, " \u683C\u5F0F\uFF1A2~64 \u4F4D\uFF0C\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u652F\u6301\u5B57\u6BCD/\u6570\u5B57/_ . -\uFF0C\u4E0D\u53EF\u542B\u8FDE\u7EED\u70B9\u53F7(..)\uFF08\u5DF2\u5B89\u88C5\u670D\u52A1\u4E0D\u53EF\u6539\u540D\uFF09 ", -1);
  Q = m("div", {
    class: "text-xs text-gray-400 mt-1 leading-4"
  }, " \u8BF7\u8F93\u5165 Windows \u7EDD\u5BF9\u8DEF\u5F84\uFF0C\u4F8B\u5982 D:\\Apps\\MyService\uFF08\u652F\u6301\u76D8\u7B26\u8DEF\u5F84\u6216 UNC \u8DEF\u5F84 \\\\server\\share\uFF09 ", -1);
  j = m("div", {
    class: "text-xs text-gray-400 mb-3 pl-[115px]"
  }, [
    p(" \u9ED8\u8BA4\u5F00\u542F NSSM \u65E5\u5FD7\u8F6E\u8F6C\uFF0810MB\uFF09\uFF0C\u672A\u586B\u5199\u65F6\u81EA\u52A8\u843D\u76D8\u5230 "),
    m("code", {
      class: "font-mono"
    }, "<WorkDirectory>\\logs\\stdout.log"),
    p(" \u4E0E "),
    m("code", {
      class: "font-mono"
    }, "stderr.log"),
    p("\u3002 ")
  ], -1);
  J = {
    class: "w-full"
  };
  Y = {
    class: "flex flex-wrap gap-2 mb-2"
  };
  ee = {
    key: 0,
    class: "text-xs text-gray-400"
  };
  le = {
    class: "flex gap-2"
  };
  ae = L({
    __name: "form",
    props: {
      formInline: {},
      disableServiceName: {
        type: Boolean
      }
    },
    setup(D, { expose: N }) {
      const C = D, V = g(), t = g(C.formInline), c = g(""), k = /^[A-Za-z0-9][A-Za-z0-9_.-]{1,63}$/, R = /^[A-Za-z]:[\\/]/, U = /^\\\\[^\\]+\\[^\\]+/;
      function v(s) {
        for (let l = 0; l < s.length; l++) {
          const a = s.charCodeAt(l);
          if (a <= 31 || a === 127) return true;
        }
        return false;
      }
      function _(s, l) {
        return (a, n, u) => {
          const d = n != null ? n : "";
          if (!d.trim()) {
            if (l) {
              u(new Error(`\u8BF7\u8F93\u5165${s}`));
              return;
            }
            if (v(d)) {
              u(new Error(`${s}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
              return;
            }
            u();
            return;
          }
          if (v(d)) {
            u(new Error(`${s}\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26`));
            return;
          }
          if (d.includes('"')) {
            u(new Error(`${s}\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")`));
            return;
          }
          u();
        };
      }
      const A = {
        serviceName: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165 Windows \u670D\u52A1\u540D",
            trigger: "blur"
          },
          {
            validator: (s, l, a) => {
              const n = (l != null ? l : "").trim();
              if (!n) {
                a();
                return;
              }
              if (!k.test(n) || n.includes("..")) {
                a(new Error("\u987B\u4EE5\u5B57\u6BCD\u6216\u6570\u5B57\u5F00\u5934\uFF0C\u4EC5\u5141\u8BB8\u5B57\u6BCD\u3001\u6570\u5B57\u3001\u4E0B\u5212\u7EBF(_)\u3001\u70B9(.)\u3001\u8FDE\u5B57\u7B26(-)\uFF0C\u957F\u5EA6 2~64 \u4F4D\uFF0C\u4E14\u4E0D\u80FD\u5305\u542B\u8FDE\u7EED\u70B9\u53F7(..)"));
                return;
              }
              a();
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
            message: "\u8BF7\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55\uFF08AppDirectory\uFF09",
            trigger: "blur"
          },
          {
            validator: (s, l, a) => {
              const n = l != null ? l : "";
              if (!n.trim()) {
                a(new Error("\u8BF7\u8F93\u5165\u5DE5\u4F5C\u76EE\u5F55\uFF08AppDirectory\uFF09"));
                return;
              }
              if (v(n)) {
                a(new Error("\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u63A7\u5236\u5B57\u7B26"));
                return;
              }
              const u = n.trim();
              if (u.includes('"')) {
                a(new Error('\u5DE5\u4F5C\u76EE\u5F55\u4E0D\u80FD\u5305\u542B\u53CC\u5F15\u53F7(")'));
                return;
              }
              if (!R.test(u) && !U.test(u)) {
                a(new Error("\u5DE5\u4F5C\u76EE\u5F55\u5FC5\u987B\u4E3A Windows \u7EDD\u5BF9\u8DEF\u5F84\uFF08\u4F8B\u5982 D:\\Apps\\MyService \u6216 \\\\server\\share\uFF09"));
                return;
              }
              a();
            },
            trigger: "blur"
          }
        ],
        executablePath: [
          {
            required: true,
            message: "\u8BF7\u8F93\u5165\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
            trigger: "blur"
          },
          {
            validator: _("\u4E3B\u7A0B\u5E8F\u8DEF\u5F84", true),
            trigger: "blur"
          }
        ],
        stdoutLogPath: [
          {
            validator: _("\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7\u8DEF\u5F84", false),
            trigger: "blur"
          }
        ],
        stderrLogPath: [
          {
            validator: _("\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7\u8DEF\u5F84", false),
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
      }, W = E(() => `${(t.value.workDirectory || "<WorkDirectory>").replace(/[\\/]+$/, "")}\\logs\\stdout.log`), $ = E(() => `${(t.value.workDirectory || "<WorkDirectory>").replace(/[\\/]+$/, "")}\\logs\\stderr.log`);
      function b() {
        const s = c.value.trim();
        s && (t.value.preservePatterns.includes(s) || t.value.preservePatterns.push(s), c.value = "");
      }
      function T(s) {
        t.value.preservePatterns = t.value.preservePatterns.filter((l) => l !== s);
      }
      function O() {
        t.value.preservePatterns = [
          ...X
        ];
      }
      function q() {
        return V.value;
      }
      return N({
        getRef: q
      }), (s, l) => {
        const a = i("el-input"), n = i("el-form-item"), u = i("el-col"), d = i("el-row"), h = i("el-divider"), B = i("el-tag"), x = i("el-button"), y = i("el-input-number"), w = i("el-switch"), F = i("el-form");
        return f(), P(F, {
          ref_key: "ruleFormRef",
          ref: V,
          model: t.value,
          rules: A,
          "label-width": "115px"
        }, {
          default: r(() => [
            e(d, {
              gutter: 16
            }, {
              default: r(() => [
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u670D\u52A1\u540D",
                      prop: "serviceName"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.serviceName,
                          "onUpdate:modelValue": l[0] || (l[0] = (o) => t.value.serviceName = o),
                          placeholder: "\u4F8B\u5982\uFF1AMyApp.Worker",
                          disabled: s.disableServiceName,
                          clearable: ""
                        }, null, 8, [
                          "modelValue",
                          "disabled"
                        ]),
                        Z
                      ]),
                      _: 1
                    })
                  ]),
                  _: 1
                }),
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u5C55\u793A\u540D\u79F0",
                      prop: "displayName"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.displayName,
                          "onUpdate:modelValue": l[1] || (l[1] = (o) => t.value.displayName = o),
                          placeholder: "\u4F8B\u5982\uFF1A\u8BA2\u5355\u5904\u7406\u540E\u53F0\u670D\u52A1",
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
            e(d, {
              gutter: 16
            }, {
              default: r(() => [
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u5F53\u524D\u7248\u672C",
                      prop: "currentVersion"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.currentVersion,
                          "onUpdate:modelValue": l[2] || (l[2] = (o) => t.value.currentVersion = o),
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
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u670D\u52A1\u63CF\u8FF0",
                      prop: "description"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.description,
                          "onUpdate:modelValue": l[3] || (l[3] = (o) => t.value.description = o),
                          placeholder: "\u7B80\u8FF0\u8BE5\u670D\u52A1\u804C\u8D23",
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
            e(h, {
              "content-position": "left"
            }, {
              default: r(() => [
                p("\u8FDB\u7A0B\u4E0E\u8DEF\u5F84\u914D\u7F6E")
              ]),
              _: 1
            }),
            e(n, {
              label: "\u5DE5\u4F5C\u76EE\u5F55",
              prop: "workDirectory"
            }, {
              default: r(() => [
                e(a, {
                  modelValue: t.value.workDirectory,
                  "onUpdate:modelValue": l[4] || (l[4] = (o) => t.value.workDirectory = o),
                  placeholder: "\u4F8B\u5982\uFF1AD:\\Services\\OrderWorker",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ]),
                Q
              ]),
              _: 1
            }),
            e(n, {
              label: "\u4E3B\u7A0B\u5E8F\u8DEF\u5F84",
              prop: "executablePath"
            }, {
              default: r(() => [
                e(a, {
                  modelValue: t.value.executablePath,
                  "onUpdate:modelValue": l[5] || (l[5] = (o) => t.value.executablePath = o),
                  placeholder: "\u7EDD\u5BF9\u8DEF\u5F84\u6216\u76F8\u5BF9\u5DE5\u4F5C\u76EE\u5F55\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1AOrderWorker.exe \u6216 D:\\Services\\OrderWorker\\OrderWorker.exe",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ])
              ]),
              _: 1
            }),
            e(n, {
              label: "\u542F\u52A8\u53C2\u6570",
              prop: "arguments"
            }, {
              default: r(() => [
                e(a, {
                  modelValue: t.value.arguments,
                  "onUpdate:modelValue": l[6] || (l[6] = (o) => t.value.arguments = o),
                  placeholder: "\u53EF\u9009\uFF0C\u4F8B\u5982\uFF1A--urls http://0.0.0.0:5000",
                  clearable: ""
                }, null, 8, [
                  "modelValue"
                ])
              ]),
              _: 1
            }),
            e(d, {
              gutter: 16
            }, {
              default: r(() => [
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u6807\u51C6\u8F93\u51FA\u65E5\u5FD7",
                      prop: "stdoutLogPath"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.stdoutLogPath,
                          "onUpdate:modelValue": l[7] || (l[7] = (o) => t.value.stdoutLogPath = o),
                          placeholder: `\u7559\u7A7A\u9ED8\u8BA4\uFF1A${W.value}`,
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
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u6807\u51C6\u9519\u8BEF\u65E5\u5FD7",
                      prop: "stderrLogPath"
                    }, {
                      default: r(() => [
                        e(a, {
                          modelValue: t.value.stderrLogPath,
                          "onUpdate:modelValue": l[8] || (l[8] = (o) => t.value.stderrLogPath = o),
                          placeholder: `\u7559\u7A7A\u9ED8\u8BA4\uFF1A${$.value}`,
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
            j,
            e(h, {
              "content-position": "left"
            }, {
              default: r(() => [
                p("\u5347\u7EA7\u4E0E\u76D1\u63A7\u7B56\u7565")
              ]),
              _: 1
            }),
            e(n, {
              label: "\u5347\u7EA7\u4FDD\u7559\u767D\u540D\u5355"
            }, {
              default: r(() => [
                m("div", J, [
                  m("div", Y, [
                    (f(true), S(M, null, z(t.value.preservePatterns, (o) => (f(), P(B, {
                      key: o,
                      closable: "",
                      onClose: (te) => T(o)
                    }, {
                      default: r(() => [
                        p(I(o), 1)
                      ]),
                      _: 2
                    }, 1032, [
                      "onClose"
                    ]))), 128)),
                    t.value.preservePatterns.length ? H("", true) : (f(), S("span", ee, " \u6682\u65E0\u4FDD\u7559\u89C4\u5219 "))
                  ]),
                  m("div", le, [
                    e(a, {
                      modelValue: c.value,
                      "onUpdate:modelValue": l[9] || (l[9] = (o) => c.value = o),
                      size: "small",
                      placeholder: "\u8F93\u5165\u901A\u914D\u8DEF\u5F84\uFF0C\u4F8B\u5982\uFF1Aconfig/*.json\uFF0C\u6309\u56DE\u8F66\u6DFB\u52A0",
                      onKeyup: G(K(b, [
                        "prevent"
                      ]), [
                        "enter"
                      ])
                    }, null, 8, [
                      "modelValue",
                      "onKeyup"
                    ]),
                    e(x, {
                      size: "small",
                      type: "primary",
                      plain: "",
                      onClick: b
                    }, {
                      default: r(() => [
                        p(" \u6DFB\u52A0 ")
                      ]),
                      _: 1
                    }),
                    e(x, {
                      size: "small",
                      plain: "",
                      onClick: O
                    }, {
                      default: r(() => [
                        p(" \u6062\u590D\u9ED8\u8BA4 ")
                      ]),
                      _: 1
                    })
                  ])
                ])
              ]),
              _: 1
            }),
            e(d, {
              gutter: 16
            }, {
              default: r(() => [
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u505C\u670D\u8D85\u65F6(\u79D2)",
                      prop: "stopTimeoutSeconds"
                    }, {
                      default: r(() => [
                        e(y, {
                          modelValue: t.value.stopTimeoutSeconds,
                          "onUpdate:modelValue": l[10] || (l[10] = (o) => t.value.stopTimeoutSeconds = o),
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
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u5065\u5EB7\u89C2\u5BDF(\u79D2)",
                      prop: "healthCheckSeconds"
                    }, {
                      default: r(() => [
                        e(y, {
                          modelValue: t.value.healthCheckSeconds,
                          "onUpdate:modelValue": l[11] || (l[11] = (o) => t.value.healthCheckSeconds = o),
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
            }),
            e(d, {
              gutter: 16
            }, {
              default: r(() => [
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u5931\u8D25\u81EA\u52A8\u56DE\u6EDA",
                      prop: "autoRollbackOnFail"
                    }, {
                      default: r(() => [
                        e(w, {
                          modelValue: t.value.autoRollbackOnFail,
                          "onUpdate:modelValue": l[12] || (l[12] = (o) => t.value.autoRollbackOnFail = o),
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
                e(u, {
                  span: 12
                }, {
                  default: r(() => [
                    e(n, {
                      label: "\u542F\u7528\u5DE1\u68C0\u76D1\u63A7",
                      prop: "monitorEnabled"
                    }, {
                      default: r(() => [
                        e(w, {
                          modelValue: t.value.monitorEnabled,
                          "onUpdate:modelValue": l[13] || (l[13] = (o) => t.value.monitorEnabled = o),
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
                })
              ]),
              _: 1
            })
          ]),
          _: 1
        }, 8, [
          "model"
        ]);
      };
    }
  });
}));
export {
  ae as _,
  __tla
};
